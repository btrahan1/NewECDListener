using Newtonsoft.Json;
using SMFileParsingCore;
using System;
using System.Collections.Generic;

namespace SMFileWatcherCore.Reporters
{
    public class SMFileDirectReporter
    {
        private SMFolderWatcher _smWatcher;
        private Dictionary<string, string> buttonConfig;

        public string WatchDirectory { get; set; }
        public string HubURL { get; set; }

        public event Action<List<TouchActivityMessage>> OnTouchActivity;
        public event Action<string[]> OnLogLines;
        public event Action<string> OnParseError;

        public SMFileDirectReporter(string dir)
        {
            WatchDirectory = dir;
            buttonConfig = new Dictionary<string, string>();
        }

        public void UseButtons(Dictionary<string,string> dictionary)
        {
            buttonConfig = dictionary;
        }

        public void StartReporting()
        {
            
            _smWatcher = new SMFolderWatcher(WatchDirectory);
            _smWatcher.OnBytesEcho += _smWatcher_OnBytesEcho;
            _smWatcher.OnLogLines += _smWatcher_OnLogLines;
            _smWatcher.StartWatching();
        }

        private void _smWatcher_OnLogLines(string[] obj)
        {
            OnLogLines?.Invoke(obj);
        }

        public void StopReporting()
        {
            _smWatcher.StopWatching();
        }

        private void _smWatcher_OnBytesEcho(byte[] bytes)
        {
            if (bytes.Length == 0)
                return;

            List<TouchActivityMessage> messages;

            try
            {
                //List<NodeAndModule> nodeAndModules = SMFileParsing.GetNodesAndModules(bytes);
                //OnLogLines?.Invoke(new string[] { JsonConvert.SerializeObject(nodeAndModules) });
                messages = SMFileParsing.Parse(bytes, buttonConfig);
            }
            catch (Exception ex)
            {
                string bytesToBase64 = Convert.ToBase64String(bytes);
                OnParseError?.Invoke(bytesToBase64);
                return;
            }

            if (messages.Count == 0)
                return;

            OnTouchActivity?.Invoke(messages);
        }
    }
}
