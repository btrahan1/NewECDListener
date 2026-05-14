using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SMFileWatcherCore
{
    /// <summary>
    /// Watches a Radiant Log Directory and instantiates new file watchers
    /// as the log files are rotated.
    /// </summary>
    public class SMFolderWatcher
    {
        private SMFileWatcher _fileWatcher;
        private FileSystemWatcher _folderWatcher;
        public string WatchDirectory { get; set; }

        public event Action<byte[]> OnBytesEcho;
        public event Action<string[]> OnLogLines;

        public SMFolderWatcher(string dir)
        {
            WatchDirectory = dir;
        }

        public void StartWatching()
        {
            // 1: find current file and start watching it
            try
            {
                string filePath = LogFileInfo.GetCurrentLogFilePath(WatchDirectory);
                OnLogLines?.Invoke(new string[] { $"Got initial file path: {filePath}" });
                if (!string.IsNullOrEmpty(filePath))
                {
                    _fileWatcher = new SMFileWatcher(filePath);
                    _fileWatcher.OnBytesEcho += _fileWatcher_OnBytesEcho;
                    _fileWatcher.OnLogLines += _fileWatcher_OnLogLines;
                    _fileWatcher.StartWatching();
                }

                // 2: Set up a filesystem watcher to update our filewatcher when needed.
                _folderWatcher = new FileSystemWatcher(WatchDirectory, "Messages*.log")
                {
                    IncludeSubdirectories = false
                };
                _folderWatcher.Created += _folderWatcher_Created;
                _folderWatcher.EnableRaisingEvents = true;
            }
            catch (Exception ex)
            {
                OnLogLines?.Invoke(new string[] { "Ahhhhh " + ex.Message });
            }
        }

        private void UpdateFileWatcher()
        {
            string filePath = LogFileInfo.GetCurrentLogFilePath(WatchDirectory);
            if (string.IsNullOrEmpty(filePath))
                return;
            if (_fileWatcher == null)
                _fileWatcher = new SMFileWatcher(filePath);
            _fileWatcher.StopWatching(); // this line now blocks until the current watching thread exits

            _fileWatcher.UpdateFile(filePath);

            OnLogLines?.Invoke(new string[]
            {
                $"Watching New File: {filePath}"
            });

            _fileWatcher.StartWatchingFromPosition(0);
        }

        private void _folderWatcher_Created(object sender, FileSystemEventArgs e)
        {
            UpdateFileWatcher();
        }

        // forward logging messages from file watcher as well
        private void _fileWatcher_OnLogLines(string[] messages)
        {
            OnLogLines?.Invoke(messages);
        }

        // forward bytes from file watcher
        private void _fileWatcher_OnBytesEcho(byte[] bytes)
        {
            OnBytesEcho?.Invoke(bytes);
        }

        public void StopWatching()
        {
            _fileWatcher.StopWatching();

            _fileWatcher.OnBytesEcho -= _fileWatcher_OnBytesEcho;
            _fileWatcher.OnLogLines -= _fileWatcher_OnLogLines;

            _folderWatcher.EnableRaisingEvents = false;
        }
    }
}
