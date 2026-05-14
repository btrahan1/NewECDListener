// Removed FTPSTools to bypass broken NuGet feeds
using Newtonsoft.Json;
using SMFileParsingCore;
using SMFileWatcherCore.SignalR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SMFileWatcherCore.Reporters
{
    public class SMFileSignalRReporter
    {
        private SMFolderWatcher _smWatcher;
        private RecyclerServerHubClient _hubClient;

        public string WatchDirectory { get; set; }
        public string HubURL { get; set; }

        public event Action<string[]> OnLogLines;
        public event Action<string> OnParseError;

        public SMFileSignalRReporter(string dir, string url)
        {
            WatchDirectory = dir;
            HubURL = url;
        }

        public async Task StartReporting()
        {
            try
            {
                await SetupHubClient();
            }
            catch (Exception ex)
            {
                OnLogLines?.Invoke(new string[]
                {
                    "Error During SignalR Hub Connection",
                    ex.Message
                });
                return;
            }

            _smWatcher = new SMFolderWatcher(WatchDirectory);
            _smWatcher.OnBytesEcho += _smWatcher_OnBytesEcho;
            _smWatcher.OnLogLines += _smWatcher_OnLogLines;
            _smWatcher.StartWatching();
        }

        private void _smWatcher_OnLogLines(string[] messages)
        {
            OnLogLines?.Invoke(messages);
        }

        private async Task SetupHubClient()
        {
            _hubClient = new RecyclerServerHubClient(HubURL);
            _hubClient.OnMessage += _hubClient_OnMessage;
            await _hubClient.StartConnection();
        }

        private void _hubClient_OnMessage(string message)
        {
            OnLogLines?.Invoke(new string[] { message });
        }

        public void StopReporting()
        {
            _smWatcher.StopWatching();
            _hubClient.Dispose();
        }

        private async void _smWatcher_OnBytesEcho(byte[] bytes)
        {
            if (bytes.Length == 0)
                return;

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
                    ex.Message
                });

                string bytesToBase64 = Convert.ToBase64String(bytes);
                OnParseError?.Invoke(bytesToBase64);

                return;
            }

            if (messages.Count == 0)
                return;

            try
            {
                string touchActivityJSON = JsonConvert.SerializeObject(messages);
                await _hubClient.ReportTouchActivity(touchActivityJSON);
            }
            catch { }
        }
    }
}
