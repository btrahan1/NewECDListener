using Newtonsoft.Json;
using SMFileParsingCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SMFileWatcherCore.Reporters
{
    /// <summary>
    /// Watches the log file and reports the results over TCP
    /// </summary>
    public class SMFileTCPReporter
    {
        private SMFileWatcher _fileWatcher;

        public string WatchDirectory { get; set; }
        public string SendIP { get; set; }
        public List<TerminalToPortConfig> TerminalPortSetup { get; set; }

        public delegate void LogLinesHandler(string[] messages);
        public event LogLinesHandler OnLogLines;

        public delegate void ErrorMessageHandler(string errorMessageStr);
        public event ErrorMessageHandler OnParseError;

        public SMFileTCPReporter(string watchDirectory, string sendIP, List<TerminalToPortConfig> config)
        {
            WatchDirectory = watchDirectory;
            SendIP = sendIP;
            TerminalPortSetup = config;
        }

        public void StartReporting()
        {
            string filePath = LogFileInfo.GetCurrentLogFilePath(WatchDirectory);
            OnLogLines?.Invoke(new string[] { "Found File:", filePath });

            _fileWatcher = new SMFileWatcher(filePath);
            _fileWatcher.OnLogLines += _fileWatcher_OnMessage;
            _fileWatcher.OnBytesEcho += _fileWatcher_OnBytesEcho;
            _fileWatcher.StartWatching();
        }

        private void _fileWatcher_OnMessage(string[] messages)
        {
            OnLogLines?.Invoke(messages);
        }

        private void _fileWatcher_OnBytesEcho(byte[] bytes)
        {
            OnLogLines?.Invoke(new string[] { "Read New Log Text" });
            List<TouchActivityMessage> messages;
            try
            {
                messages = SMFileParsing.Parse(bytes, new Dictionary<string, string>());
            }
            catch (Exception ex)
            {
                OnLogLines?.Invoke(new string[]
                {
                    "File Parse Error",
                    GetExceptionMessagesRecursive(ex),
                    ex.StackTrace
                });

                string bytesToBase64 = Convert.ToBase64String(bytes);
                OnParseError?.Invoke(bytesToBase64);

                return;
            }

            OnLogLines?.Invoke(new string[] {
                $"Received {messages.Count} button presses",
                JsonConvert.SerializeObject(messages)
            });

            if (messages.Count > 0)
            {
                BroadcastResults(messages);
            }
        }

        private void BroadcastResults(List<TouchActivityMessage> messages)
        {
            // split messages by terminal
            List<int> terminalIDs = messages.Select(m => m.NodeID).Distinct().ToList();
            List<int> terminalsWeSendTo = TerminalPortSetup.Select(t => t.TerminalID).Distinct().ToList();

            List<int> terminalsToSendTo = terminalIDs.Intersect(terminalsWeSendTo).ToList();

            string terminalIDsStr = JsonConvert.SerializeObject(terminalIDs);
            string terminalsWeSendToStr = JsonConvert.SerializeObject(terminalsWeSendTo);
            string terminalsToSendToStr = JsonConvert.SerializeObject(terminalsToSendTo);

            LogThis($"Terminal IDs Involved: {terminalIDsStr}. " +
                $"Terminal IDs we send to: {terminalsWeSendToStr}. " +
                $"Intersection: {terminalsToSendToStr}");

            if (terminalsToSendTo.Count == 0)
            {
                return;
            }

            foreach (int term in terminalsToSendTo)
            {
                try
                {
                    List<TouchActivityMessage> msgs = messages.Where(m => m.NodeID == term).ToList();
                    string msgsJSON = JsonConvert.SerializeObject(msgs);
                    msgsJSON += "\r\n";
                    int portNum = TerminalPortSetup.Where(t => t.TerminalID == term).First().Port;

                    TcpClient client = new TcpClient(SendIP, portNum);
                    NetworkStream nwStream = client.GetStream();
                    byte[] bytesToSend = Encoding.ASCII.GetBytes(msgsJSON);

                    LogThis($"Sending message to IP {SendIP} on port {portNum}");

                    nwStream.Write(bytesToSend, 0, bytesToSend.Length);
                    client.Close();
                }
                catch (Exception ex)
                {
                    LogThis(ex.Message);
                }
            }
        }

        private void LogThis(string msg)
        {
            string logDir = $"{Environment.CurrentDirectory}\\Logs";
            Directory.CreateDirectory(logDir);
            string fn = $"{logDir}\\TCPReporter.txt";

            File.AppendAllText(fn, msg);
            File.AppendAllText(fn, Environment.NewLine);
        }

        public void StopReporting()
        {
            _fileWatcher.OnBytesEcho -= _fileWatcher_OnBytesEcho;
            _fileWatcher.OnLogLines -= _fileWatcher_OnMessage;
            _fileWatcher.StopWatching();
        }

        private string GetExceptionMessagesRecursive(Exception ex)
        {
            string message = $"{ex.GetType().Name}: {ex.Message}{Environment.NewLine}";
            if (ex.InnerException == null)
            {
                return message;
            }
            return message + GetExceptionMessagesRecursive(ex.InnerException);
        }
    }
}
