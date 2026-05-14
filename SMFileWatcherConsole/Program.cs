using ECDSite;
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

namespace SMFileWatcherConsole
{
    internal class Program
    {
        private static bool connected = false;
        private static ECDSiteClient ecdClient;
        private static RadiantDBSync operatorSync;
        private static SMJsonFolderWatcher jsonReporter;

        private static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) => {
                Console.WriteLine("\n🚀 [CRITICAL ERROR] 🚀");
                Console.WriteLine(e.ExceptionObject.ToString());
                Console.WriteLine("\nPress any key to close...");
                Console.ReadKey();
            };

            // Catch DLL loading errors early
            AppDomain.CurrentDomain.AssemblyResolve += (s, e) => {
                Console.WriteLine($"[!!!] FAILED TO RESOLVE ASSEMBLY: {e.Name}");
                return null;
            };

            Console.WriteLine("---------------------------------------------");
            Console.WriteLine(" RADIANT V15 WATCHER CONSOLE (DIAG MODE v5) ");
            Console.WriteLine($" Build Date: {File.GetLastWriteTime(System.Reflection.Assembly.GetExecutingAssembly().Location)}");
            Console.WriteLine("---------------------------------------------");
            
            CheckDependencies();
            ManualLoadCheck();

            try 
            {
                Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RUN ERROR] {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Console.ReadLine();
            }
        }

        private static void CheckDependencies()
        {
            string[] dlls = new string[] { 
                "ECDSiteClient.dll", 
                "RadiantDBSync.dll", 
                "SMFileParsingCore.dll", 
                "SMFileWatcherCore.dll",
                "Newtonsoft.Json.dll",
                "Microsoft.AspNet.SignalR.Client.dll",
                "RestSharp.dll",
                "System.Data.SqlServerCe.dll"
            };

            Console.WriteLine("[DIAG] Checking local DLLs...");
            foreach (var dll in dlls)
            {
                bool exists = File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dll));
                Console.WriteLine($"  - {dll}: {(exists ? "✅ FOUND" : "❌ MISSING")}");
            }
            Console.WriteLine();
        }

        private static void ManualLoadCheck()
        {
            Console.WriteLine("[DIAG] Manual DLL Load Test...");
            string[] files = { "Microsoft.AspNet.SignalR.Client.dll", "ECDSiteClient.dll" };
            foreach (var f in files)
            {
                try 
                {
                    string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, f);
                    if (File.Exists(path))
                    {
                        var asm = Assembly.LoadFrom(path);
                        Console.WriteLine($"  - {f}: LOAD SUCCESS (v{asm.GetName().Version})");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  - {f}: LOAD FAILED! {ex.Message}");
                }
            }
            Console.WriteLine();
        }

        private static void Run()
        {
            string postURL = ConfigurationManager.AppSettings.Get("PostURL");
            Console.WriteLine($"[1] Config URL: {postURL}");

            string radiantDB = ConfigurationManager.AppSettings.Get("RadiantDB");
            Console.WriteLine($"[2] Config DB: {radiantDB}");

            // Step 3: Database
            try 
            {
                Console.WriteLine("[3] Initializing DB Sync Library...");
                operatorSync = new RadiantDBSync(radiantDB);
                Console.WriteLine("  - DB Library Ready.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR @ 3] {ex.Message}");
            }

            // Step 4: JSON Watcher (Start this BEFORE the Hub Client to prove it works)
            string jsonDir = ConfigurationManager.AppSettings.Get("JsonWatchDirectory");
            if (!string.IsNullOrEmpty(jsonDir))
            {
                try {
                    Console.WriteLine($"[4] Starting v15 JSON Watcher on {jsonDir}");
                    jsonReporter = new SMJsonFolderWatcher(jsonDir);
                    jsonReporter.OnLineRead += JsonReporter_OnLineRead;
                    jsonReporter.OnLogLines += Reporter_OnLogLines;
                    jsonReporter.StartWatching();
                    Console.WriteLine("  - JSON Watcher Active.");
                } catch (Exception ex) {
                    Console.WriteLine($"[ERROR @ 4] JSON Watcher Failed: {ex.Message}");
                }
            }

            // Step 5: Hub Client (The risky part)
            Console.WriteLine("[5] Initializing Hub Client (SignalR)...");
            InitializeHub(postURL);

            Console.WriteLine("---------------------------------------------");
            Console.WriteLine(" 🛰️ WATCHER FULLY INITIALIZED! Press Enter to STOP. 🛰️");
            Console.WriteLine("---------------------------------------------");
            Console.ReadLine();
        }

        private static void InitializeHub(string url)
        {
            try
            {
                ecdClient = new ECDSiteClient(url, false, "File-Watcher-Console", "filewatcher");
                ecdClient.OnConnectionChange += EcdClient_OnConnectionChange;
                connected = ecdClient.Connected;

                Console.WriteLine("[6] Connecting to Hub...");
                ecdClient.StartConnection();
                Console.WriteLine("  - Hub Connection Initialized.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!!!] ERROR @ 5-6 (HUB CLIENT): {ex.Message}");
                Console.WriteLine("The app will keep running for JSON parsing only.");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner: {ex.InnerException.Message}");
                }
            }
        }

        private static void JsonReporter_OnLineRead(string line)
        {
            try 
            {
                var result = JsonLogParser.ParseLine(line);
                if (result != null)
                {
                    Console.WriteLine($"[JSON] {line}");
                    Console.WriteLine($"[JSON] Parsed event: {result.RecyclerCashButton} (Node {result.NodeID})");
                    ecdClient.ReportTouchActivity(JsonConvert.SerializeObject(new List<TouchActivityMessage> { result }));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[JSON] Parse Error: {ex.Message}");
            }
        }

        private static void SyncRadiantDBData()
        {
            if (!ecdClient.Connected)
                return;

            Console.WriteLine("Sync POS Operators");
            
            try
            {
                ecdClient.ReportOperators(operatorSync.GetOperators());
                Console.WriteLine("Sync finished");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error syncing operators", ex.Message);
            }

            Console.WriteLine("Sync POS Shifts");

            try
            {
                ecdClient.ReportShifts(operatorSync.GetShifts());
                Console.WriteLine("Shift Sync Finished");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error syncing shifts", ex.Message);
            }
        }

        public static void EcdClient_OnConnectionChange(bool result)
        {
            string status = result ? "Connected" : "Disconnected";
            Console.WriteLine($"ECD Client Connection Change: {status}");
            Console.WriteLine();

            bool syncOps = false;
            if (!connected && result)
                syncOps = true;
            
            connected = result;

            if (syncOps)
                SyncRadiantDBData();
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
            WriteLines(messages);
        }

        #region "Logging"

        private static string CreateErrorLogFile()
        {
            string fileName = $"{Environment.CurrentDirectory}\\ParseErrors";
            Directory.CreateDirectory(fileName);
            fileName += $"\\error_{DateTime.Now.ToString("yyyy-dd-M--HH-mm-ss")}.txt";
            return fileName;
        }

        private static void WriteLine(string line)
        {
            WriteLines(new string[] { line });
        }

        private static void WriteLines(string[] lines)
        {
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
            Console.WriteLine(string.Empty);
        }

        #endregion
    }
}
