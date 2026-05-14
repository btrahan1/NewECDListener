using ECDSite;
// Removed FTPSTools to bypass broken NuGet feeds
using Newtonsoft.Json;
using RadiantSync;
using SMFileParsingCore;
using SMFileWatcherCore;
using SMFileWatcherCore.Reporters;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.ServiceProcess;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using RestSharp;
using System.Linq;
// Removed FileLogFactory and Serilog to bypass broken NuGet feeds
using System.Linq;

namespace SMFileWatcherService
{
    public partial class SMFileWatcherService : ServiceBase
	{
		public static string watchDir = ConfigurationManager.AppSettings.Get("WatchDirectory");
		public static string eodDir = ConfigurationManager.AppSettings.Get("EODFileDirectory");
		public static string apiBase = ConfigurationManager.AppSettings.Get("APIBase");
		public static bool suppressWatchActivity = true;
		public SMFileDirectReporter reporter = new SMFileDirectReporter(watchDir);

		private static bool connected = false;
		private static ECDSiteClient ecdClient;
		private static RadiantDBSync operatorSync;
		private static string logFileName;
		private static int chunkSize;
		private static int DEFAULT_CHUNK_SIZE = 1000000;
		private Dictionary<string, string> buttonConfig;
		private System.Timers.Timer syncTimer;
		private SMJsonFolderWatcher jsonReporter;
		public SMFileWatcherService()
		{
			InitializeComponent();
		}

		protected override void OnStart(string[] args)
		{
			try
			{
                try
                {
					string waStr = ConfigurationManager.AppSettings.Get("WatchActivity");
					suppressWatchActivity = (waStr == "0");
                }
                catch  {}

				SetupLogging();

				logFileName = CreateLogFile();
				buttonConfig = LoadButtonConfigs();
				string postURL = ConfigurationManager.AppSettings.Get("PostURL");
				WriteLogLine($"Writing to hub url {postURL}");
				WriteLogLine($"Suppress file watch activity? {suppressWatchActivity}");

				ReadChunkSizeSetting();

				operatorSync = new RadiantDBSync(ConfigurationManager.AppSettings.Get("RadiantDB"));

				try 
				{
					WriteLogLine($"Initializing Hub Client: {postURL}");
					ecdClient = new ECDSiteClient(postURL, false, "File-Watcher", "filewatcher");
					ecdClient.OnSyncRequested += EcdClient_OnSyncRequested;
					ecdClient.OnEODReadRequested += EcdClient_OnEODReadRequested;
					connected = ecdClient.Connected;
					ecdClient.StartConnection();
					WriteLogLine("Hub Client Initialized.");
				}
				catch (Exception ex)
				{
					WriteLogLine($"[CRITICAL WARNING] Hub Client Failed to Initialize: {ex.Message}");
					WriteLogLine("The service will continue to run for JSON log monitoring only.");
				}

				if (!suppressWatchActivity)
                {
					string watchDir = ConfigurationManager.AppSettings.Get("WatchDirectory");
					WriteLogLines(new string[] { "Watch Directory:", watchDir });

					SMFileDirectReporter reporter = new SMFileDirectReporter(watchDir);
					WriteLogLine("Created file reporter");
					reporter.UseButtons(buttonConfig);
					WriteLogLine("Use button config in reporter");
					reporter.OnLogLines += Reporter_OnLogLines;
					reporter.OnParseError += Reporter_OnParseError;
					reporter.OnTouchActivity += Reporter_OnTouchActivity;
					WriteLogLine("Registered for reporter events");

					WriteLogLine("Start Reporting...");
					reporter.StartReporting();
					WriteLogLine("Started Reporting!");
				} else
                {
					WriteLogLine("Suppress Watch Activity");
                }

				string jsonDir = ConfigurationManager.AppSettings.Get("JsonWatchDirectory");
				if (!string.IsNullOrEmpty(jsonDir))
				{
					WriteLogLine($"Setting up JSON monitoring on {jsonDir}");
					jsonReporter = new SMJsonFolderWatcher(jsonDir);
					jsonReporter.OnLineRead += JsonReporter_OnLineRead;
					jsonReporter.OnLogLines += Reporter_OnLogLines;
					jsonReporter.StartWatching();
					WriteLogLine("JSON Monitoring Started!");
				}

				try 
				{
					WriteLogLine("Sync DB Data...");
					SyncRadiantDBData();
					WriteLogLine("DB Data Synced!");
				}
				catch (Exception ex)
				{
					WriteLogLine($"DB Sync Failed (Non-Critical for log testing): {ex.Message}");
				}

				try
				{
					WriteLogLine("Setup sync timer...");
					SetupSyncTimer();
					WriteLogLine("Sync timer setup!");
				}
				catch (Exception ex)
				{
					WriteLogLine($"Sync Timer Setup Failed: {ex.Message}");
				}
			}
			catch (Exception ex)
			{
				WriteLogLines("Exception:", ex.Message, ex.StackTrace);
				throw;
			}
		}

		private void ReadChunkSizeSetting()
        {
			string chunkSizeStr = ConfigurationManager.AppSettings.Get("TransmitChunkSize");
			if (!string.IsNullOrEmpty(chunkSizeStr))
			{
				if (int.TryParse(chunkSizeStr, out int chunkSizeParsed))
				{
					chunkSize = chunkSizeParsed;
				}
				else
				{
					chunkSize = DEFAULT_CHUNK_SIZE;
				}
			}
			else
			{
				chunkSize = DEFAULT_CHUNK_SIZE;
			}

			WriteLogLine($"Using file transmit chunk size of {chunkSize}");
		}

        private async void EcdClient_OnEODReadRequested(string dateStr)
        {
            try
            {
				WriteLogLine($"Received EOD message for day: {dateStr}");
                WriteLogLine($"Starting process to look for file(s) for this date");

				// 1: Find the file or files
                var filenames = GetEODFilenamesForDate(dateStr);
				if (filenames.Count == 0)
				{
					// TODO: Fire alert
					WriteLogLine($"Unable to find EOD files for date {dateStr}");
					return;
				}

				await SendFileGroupHeaderMessage(dateStr);

				foreach (var filename in filenames ) 
				{
					await TransmitEODFile(dateStr, filename, chunkSize);
				}

				await SendFileGroupFooterMessage();
			}
            catch (Exception ex)
            {
				WriteLogLine($"Error in EOD Read: {ex.Message}");
            }		
			
        }

		// retrying to test that the files are present will now happen in this method
		private List<string> GetEODFilenamesForDate(string dateStr)
		{
			int attemptsRemaining = 720;	// look for about an hour
			int millisecondDelay = 5000;
			bool filesValid = false;
			string folderName = Path.Combine(eodDir, dateStr);
			var fileNames = new List<string>();

			string searchStr = $"NAXML-POSJournal_Closed_{dateStr}*";

			while (!filesValid && attemptsRemaining > 0)
			{
				var filesInDir = Directory.GetFiles(folderName, searchStr);
                filesValid = ValidateFileNames(filesInDir);

				if (filesValid)
				{
					WriteLogLine($"Files found with {attemptsRemaining} attempts remaining");
					fileNames = filesInDir.ToList();
					break; 
				}

                attemptsRemaining--;
                WriteLogLine($"File not found, {attemptsRemaining} attempts remaining");
                Thread.Sleep(millisecondDelay);
			}

            return fileNames;
        }

		private bool ValidateFileNames(string[] files)
		{
			if (files.Length == 0) return false;

            // cover the case where there are supposed to be multiple files, but only a subset exist
			// ex. 1of2 is there but 2of2 is not
            var firstFile = files.First();

            var lastUnderscore = firstFile.LastIndexOf('_');
            var lastPeriod = firstFile.LastIndexOf(".");

            var substr = firstFile.Substring(lastUnderscore + 1, lastPeriod - lastUnderscore - 1);
            var fIdx = substr.IndexOf('f');

            var secondNum = substr.Substring(fIdx + 1, substr.Length - fIdx - 1);
			var secondNumInt = int.Parse(secondNum);

			return files.Length == secondNumInt;
		}

        private async Task TransmitEODFile(string dateStr, string actualFileName, int chunkSize)
        {
            try
            {
				// Send File Header message to Recycler Server
				await SendFileHeaderMessage(dateStr);

                int bytesRead;
                var buffer = new byte[chunkSize];

                using (var file = File.OpenRead(actualFileName))
                {
                    bytesRead = await file.ReadAsync(buffer, 0, chunkSize);
					WriteLogLine($"EOD Transmit read {bytesRead} bytes from the file");
                    while (bytesRead > 0)
                    {
						byte[] outputBytes = new byte[bytesRead];
						Buffer.BlockCopy(buffer, 0, outputBytes, 0, bytesRead);
						await SendFileContentChunk(outputBytes);
						WriteLogLine($"EOD File Transmit");
						bytesRead = await file.ReadAsync(buffer, 0, chunkSize);
						WriteLogLine($"EOD Transmit read {bytesRead} bytes from the file");
					}
                }

				WriteLogLine("Reached end of file. Send footer message");
                await SendFileFooterMessage();
            }
            catch (Exception ex)
            {
				WriteLogLines("Error transmitting EOD file", ex.Message);
            }			
        }

        private async Task SendFileContentChunk(byte[] buffer)
        {
			RestClient client = new RestClient($"{apiBase}/eodcontent");
			RestRequest request = new RestRequest(Method.POST);
			request.AddHeader("Content-Type", "application/pdf");
			request.AddHeader("Content-Disposition",
				string.Format("file; filename=\"{0}\"; documentid={1}; fileExtension=\"{2}\"","filename", "id", "xml"));
			request.AddParameter("application/pdf", buffer, ParameterType.RequestBody);
			await client.ExecuteAsync(request);
		}

        private async Task SendFileGroupHeaderMessage(string dateStr)
        {
            RestClient client = new RestClient($"{apiBase}/eodfilegroupheader");
            RestRequest request = new RestRequest(Method.POST);
            request.AddParameter("datestr", dateStr, "text/xml", ParameterType.RequestBody);
            await client.ExecuteAsync(request);
        }

        private async Task SendFileHeaderMessage(string dateStr)
        {
			RestClient client = new RestClient($"{apiBase}/eodheader");
			RestRequest request = new RestRequest(Method.POST);
			request.AddParameter("datestr", dateStr, "text/xml", ParameterType.RequestBody);
			await client.ExecuteAsync(request);
        }

		private async Task SendFileFooterMessage()
        {
			RestClient client = new RestClient($"{apiBase}/eodfooter");
			RestRequest request = new RestRequest(Method.POST);
			await client.ExecuteAsync(request);
		}

        private async Task SendFileGroupFooterMessage()
        {
            RestClient client = new RestClient($"{apiBase}/eodfilegroupfooter");
            RestRequest request = new RestRequest(Method.POST);
            await client.ExecuteAsync(request);
        }

        private void EcdClient_OnSyncRequested()
        {
			SyncRadiantDBData();
        }

        private void SetupSyncTimer()
		{
			// every hour
			syncTimer = new System.Timers.Timer(60 * 60 * 1000);
			syncTimer.Elapsed += NewSyncEvent;
			syncTimer.Start();
		}

		private void NewSyncEvent(object sender, System.Timers.ElapsedEventArgs e)
		{
			SyncRadiantDBData();
		}

		protected override void OnStop()
		{
			try
			{
				if (syncTimer != null)
				{
					syncTimer.Stop();
					syncTimer.Dispose();
				}
				if (reporter != null)
				{
					reporter?.StopReporting();
					//reporter.OnLogLines -= Reporter_OnLogLines;
					//reporter.OnParseError -= Reporter_OnParseError;
					//reporter.OnTouchActivity -= Reporter_OnTouchActivity;
				}
				if (jsonReporter != null)
				{
					jsonReporter.StopWatching();
				}

				ecdClient?.Dispose();
			}
			catch (Exception ex)
			{
				WriteLogLines(new string[] { "Problem stopping service", ex.Message });
			}
		}

		private static void SyncRadiantDBData()
		{
			if (!ecdClient.Connected)
				return;

			SyncOperatorsSafe();
			SyncShiftsSafe();
			SyncTendersSafe();
		}

		private static void SyncOperatorsSafe()
        {

			try
			{
				WriteLogLine("Sync POS Operators");
				ecdClient.ReportOperators(operatorSync.GetItems<Operator>());
				WriteLogLine("Operator Sync finished");
			}
			catch (Exception ex)
			{
				WriteLogLines("Error syncing operators", ex.Message);
			}
		}

		private static void SyncShiftsSafe()
        {
			try
			{
				WriteLogLine("Sync POS Shifts");
				List<POS_Shift> shiftsFromDB = operatorSync.GetItems<POS_Shift>();
				WriteLogLine($"Read {shiftsFromDB.Count} shifts from Radiant DB");
				List<POS_Shift> recentShifts = shiftsFromDB.OrderByDescending(x => x.business_date).Take(20).ToList();
				WriteLogLine($"Sending {recentShifts.Count} most recent shifts from Radiant DB");
				ecdClient.ReportShifts(recentShifts);
				//ecdClient.ReportShifts(operatorSync.GetItems<POS_Shift>());
				WriteLogLine("Shifts Sync finished");
			}
			catch (Exception ex)
			{
				WriteLogLines("Error syncing Shifts", ex.Message);
			}
		}

		private static void SyncTendersSafe()
        {
            try
            {
				WriteLogLine("Sync Radiant Tenders");
				ecdClient.ReportTenders(operatorSync.GetItems<Tender>());

            }
            catch (Exception ex)
            {
				WriteLogLines("Error syncing tenders", ex.Message);
            }
        }

		private static Dictionary<string, string> LoadButtonConfigs()
		{
			try
			{
				// empty dictionary if file doesn't exist
				string filePath = $"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}\\ButtonSetup.xml";
				if (!File.Exists(filePath))
					return new Dictionary<string, string>();

				XmlDocument buttonDoc = new XmlDocument();
				buttonDoc.LoadXml(File.ReadAllText(filePath));
				Dictionary<string, string> result = new Dictionary<string, string>();

				foreach (XmlNode childNode in buttonDoc.DocumentElement.ChildNodes)
				{
					try
					{
						if (childNode.Name == "#comment")
							continue;
						result.Add(childNode.Attributes.GetNamedItem("name").Value, childNode.InnerText);
					}
					catch { }
				}

				return result;
			}
			catch
			{
				return new Dictionary<string, string>();
			}
		}

		private static void Reporter_OnTouchActivity(List<TouchActivityMessage> obj)
		{
			ecdClient.ReportTouchActivity(JsonConvert.SerializeObject(obj));
		}

		private static void Reporter_OnParseError(string errorMessageStr)
		{
			string fileName = CreateErrorLogFile();
			File.WriteAllText(fileName, errorMessageStr);
		}

		private static void Reporter_OnLogLines(string[] messages)
		{
			WriteLogLines(messages);
		}

		private void JsonReporter_OnLineRead(string line)
		{
			try
			{
				var msg = JsonLogParser.ParseLine(line);
				if (msg != null && !string.IsNullOrEmpty(msg.RecyclerCashButton))
				{
					WriteLogLine($"JSON Touch Activity Detected: {msg.RecyclerCashButton} on node {msg.NodeID}");
					Reporter_OnTouchActivity(new List<TouchActivityMessage> { msg });
				}
			}
			catch (Exception ex)
			{
				WriteLogLine($"Error parsing JSON line: {ex.Message}");
			}
		}

		private static string CreateErrorLogFile()
		{
			string fileName = $"{Environment.CurrentDirectory}\\ParseErrors";
			Directory.CreateDirectory(fileName);
			fileName += $"\\error_{DateTime.Now.ToString("yyyy-dd-M--HH-mm-ss")}.txt";
			return fileName;
		}

		private static string CreateLogFile()
		{
			string fileName = $"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}\\FileWatcherLog";
			Directory.CreateDirectory(fileName);
			fileName += $"\\log_{DateTime.Now:yyyy-dd-M}.txt";
			return fileName;
		}

		private static void WriteLogLine(string line)
		{
			WriteLogLines(new string[] { line });
		}

		private static void WriteLogLines(params string[] lines)
		{
			try
			{
				string logFileName = CreateLogFile();
				string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
				var formattedLines = lines.Select(l => $"{timestamp} | {l}");
				File.AppendAllLines(logFileName, formattedLines);
			}
			catch { }
		}

		private string GetOrCreateLogDirectory()
        {
			string path = $"{Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)}\\FileWatcherLog";
			Directory.CreateDirectory(path);
			return path;
        }

		private void SetupLogging()
		{
			// Simple logger setup
			GetOrCreateLogDirectory();
		}
	}
}
