using System;
using System.IO;
using System.Linq;

namespace SMFileWatcherCore
{
    public class SMJsonFolderWatcher
    {
        private SMJsonFileWatcher _fileWatcher;
        private FileSystemWatcher _folderWatcher;
        public string WatchDirectory { get; set; }
        public string FilePattern { get; set; }

        public event Action<string> OnLineRead;
        public event Action<string[]> OnLogLines;

        public SMJsonFolderWatcher(string dir, string pattern = "RPOS-remote-clients-log-*.json")
        {
            WatchDirectory = dir;
            FilePattern = pattern;
        }

        public void StartWatching()
        {
            try
            {
                if (!Directory.Exists(WatchDirectory))
                {
                    OnLogLines?.Invoke(new string[] { $"JSON Watch Directory does not exist: {WatchDirectory}" });
                    return;
                }

                string filePath = GetLatestLogFilePath();
                if (!string.IsNullOrEmpty(filePath))
                {
                    _fileWatcher = new SMJsonFileWatcher(filePath);
                    _fileWatcher.OnLineRead += (line) => OnLineRead?.Invoke(line);
                    _fileWatcher.OnLogLines += (lines) => OnLogLines?.Invoke(lines);
                    
                    // Start from end of file to avoid processing old data on service start
                    long startPos = new FileInfo(filePath).Length;
                    _fileWatcher.StartWatchingFromPosition(startPos);
                }

                _folderWatcher = new FileSystemWatcher(WatchDirectory, FilePattern)
                {
                    IncludeSubdirectories = false
                };
                _folderWatcher.Created += (s, e) => UpdateFileWatcher();
                _folderWatcher.EnableRaisingEvents = true;
            }
            catch (Exception ex)
            {
                OnLogLines?.Invoke(new string[] { "JSON Folder Watcher Error: " + ex.Message });
            }
        }

        private string GetLatestLogFilePath()
        {
            var files = Directory.GetFiles(WatchDirectory, FilePattern);
            if (files.Length == 0) return null;

            // Sort by creation time / name to get the latest one
            return files.OrderByDescending(f => f).FirstOrDefault();
        }

        private void UpdateFileWatcher()
        {
            string filePath = GetLatestLogFilePath();
            if (string.IsNullOrEmpty(filePath)) return;

            if (_fileWatcher != null)
            {
                _fileWatcher.StopWatching();
                _fileWatcher.UpdateFile(filePath);
            }
            else
            {
                _fileWatcher = new SMJsonFileWatcher(filePath);
                _fileWatcher.OnLineRead += (line) => OnLineRead?.Invoke(line);
                _fileWatcher.OnLogLines += (lines) => OnLogLines?.Invoke(lines);
            }

            OnLogLines?.Invoke(new string[] { $"JSON Watcher Switched to File: {filePath}" });
            
            long startPos = new FileInfo(filePath).Length;
            _fileWatcher.StartWatchingFromPosition(startPos);
        }

        public void StopWatching()
        {
            _fileWatcher?.StopWatching();
            if (_folderWatcher != null)
                _folderWatcher.EnableRaisingEvents = false;
        }
    }
}
