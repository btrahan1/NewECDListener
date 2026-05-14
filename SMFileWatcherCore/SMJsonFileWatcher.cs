using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SMFileWatcherCore
{
    public class SMJsonFileWatcher
    {
        private AutoResetEvent OnStopped = new AutoResetEvent(false);
        public bool KeepWatching { get; set; }
        public string FilePath { get; set; }

        public event Action<string> OnLineRead;
        public event Action<string[]> OnLogLines;

        public SMJsonFileWatcher(string filePath)
        {
            FilePath = filePath;
        }

        public void UpdateFile(string newPath)
        {
            FilePath = newPath;
        }

        public void StartWatchingFromPosition(long currentPosition)
        {
            OnLogLines?.Invoke(new string[] { $"[{DateTime.Now}] JSON Watcher Spawned: {FilePath} at pos {currentPosition}" });
            KeepWatching = true;
            Task.Run(() =>
            {
                long lastReadLength = currentPosition;
                while (KeepWatching)
                {
                    try
                    {
                        FileInfo fInfo = new FileInfo(FilePath);
                        if (fInfo.Exists)
                        {
                            fInfo.Refresh();
                            if (fInfo.Length > lastReadLength)
                            {
                                using (FileStream fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                                {
                                    fs.Seek(lastReadLength, SeekOrigin.Begin);
                                    using (StreamReader reader = new StreamReader(fs))
                                    {
                                        string line;
                                        while ((line = reader.ReadLine()) != null)
                                        {
                                            if (!string.IsNullOrEmpty(line))
                                            {
                                                OnLineRead?.Invoke(line);
                                            }
                                        }
                                        lastReadLength = fs.Position;
                                    }
                                }
                            }
                            else if (fInfo.Length < lastReadLength)
                            {
                                // File truncated or rolled over
                                lastReadLength = 0;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        OnLogLines?.Invoke(new string[] { "JSON File Watcher Exception", ex.Message });
                    }
                    Thread.Sleep(1000);
                }
                OnLogLines?.Invoke(new string[] { $"[{DateTime.Now}] JSON Watcher Destroyed" });
                OnStopped.Set();
            });
        }

        public void StopWatching()
        {
            KeepWatching = false;
            OnStopped.WaitOne();
        }
    }
}
