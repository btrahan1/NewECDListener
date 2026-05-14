using Newtonsoft.Json;
using SMFileParsingCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SMFileWatcherCore.Reporters
{
    public class SMFileHttpReporter
    {
        private SMFileWatcher _fileWatcher;

        public string WatchDirectory { get; set; }
        public string PostURL { get; set; }

        public static readonly HttpClient client = new HttpClient();
        public static HttpResponseMessage response = new HttpResponseMessage();

        public delegate void APICallHandler(bool success);
        public event APICallHandler OnAPICall;

        public SMFileHttpReporter(string watchDirectory, string postURL)
        {
            WatchDirectory = watchDirectory;
            PostURL = postURL;
        }

        public void StartReporting()
        {
            string filePath = LogFileInfo.GetCurrentLogFilePath(WatchDirectory);

            _fileWatcher = new SMFileWatcher(filePath);
            _fileWatcher.OnBytesEcho += FileWatcher_OnBytesEcho;
            _fileWatcher.StartWatching();
        }

        private async void FileWatcher_OnBytesEcho(byte[] bytes)
        {
            if (bytes.Length == 0)
                return;

            List<TouchActivityMessage> messages = SMFileParsing.Parse(bytes, new Dictionary<string, string>());
            if (messages.Count > 0)
            {
                await PostMessages(messages);
            }
        }

        public void StopReporting()
        {
            _fileWatcher.OnBytesEcho -= FileWatcher_OnBytesEcho;
            _fileWatcher.StopWatching();
        }

        private async Task PostMessages(List<TouchActivityMessage> messages)
        {
            string messagesJSON = JsonConvert.SerializeObject(messages);
            try
            {
                HttpRequestMessage request = new HttpRequestMessage
                {
                    RequestUri = new Uri(PostURL),
                    Content = new StringContent(messagesJSON),
                    Method = HttpMethod.Post
                };
                request.Headers.Clear();
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                await client.SendAsync(request);
                OnAPICall?.Invoke(true);
            }
            catch
            {
                OnAPICall?.Invoke(false);
            }

        }
    }
}
