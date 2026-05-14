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
    /// Instantiate this class to watch a single log file
    /// </summary>
    public class SMFileWatcher
    {
        private AutoResetEvent OnStopped = new AutoResetEvent(false);
        public bool KeepWatching { get; set; }
        public string FilePath { get; set; }

        public delegate void BytesEchoHandler(byte[] bytes);
        /// <summary>
        /// Subscribe to this event to get notified of new byte arrays written to the file
        /// </summary>
        public event BytesEchoHandler OnBytesEcho;

        public delegate void LogLinesHandler(string[] messages);
        public event LogLinesHandler OnLogLines;

        public SMFileWatcher(string filePath)
        {
            FilePath = filePath;
        }

        public void UpdateFile(string newPath)
        {
            FilePath = newPath;
        }

        public void StartWatchingFromPosition(long currentPosition)
        {
            OnLogLines?.Invoke(new string[] { $"[{DateTime.Now}] Watcher Spawned. Current position = {currentPosition}" });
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
                            long fileSize = fInfo.Length;
                            OnLogLines?.Invoke(new string[] { $"File Size: {fileSize}, lastRead: {lastReadLength} File Name: {fInfo.Name}" });
                            if (fileSize > lastReadLength)
                            {
                                using (FileStream fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                                {
                                    fs.Seek(lastReadLength, SeekOrigin.Begin);
                                    byte[] buffer = new byte[fileSize - lastReadLength];

                                    while (true)
                                    {
                                        int countToRead = Math.Min(buffer.Length, 460);
                                        int bytesRead = fs.Read(buffer, 0, countToRead);
                                        byte[] bytesToReturn = new byte[countToRead];
                                        for (int i = 0; i < countToRead; i++)
                                        {
                                            bytesToReturn[i] = buffer[i];
                                        }
                                        lastReadLength += bytesRead;

                                        if (bytesRead == 0)
                                        {
                                            break;
                                        }

                                        OnBytesEcho?.Invoke(bytesToReturn);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        OnLogLines?.Invoke(new string[] { "File Watcher Exception", ex.Message, ex.StackTrace });
                    }

                    Thread.Sleep(500);
                }
                OnLogLines?.Invoke(new string[] { $"[{DateTime.Now}] Watcher Destroyed" });
                OnStopped.Set();
            });
        }

        /// <summary>
        /// Start watching the file
        /// </summary>
        public void StartWatching()
        {
            long currentPosition = LogFileInfo.GetLogFileLength(FilePath);
            StartWatchingFromPosition(currentPosition);
        }

        /// <summary>
        /// Stop Watching the file.
        /// </summary>
        public void StopWatching()
        {
            KeepWatching = false;
            OnStopped.WaitOne(); // blocks until the watch method exits
        }

        //private string GetExceptionMessagesRecursive(Exception ex)
        //{
        //    string message = $"{ex.GetType().Name}: {ex.Message}{Environment.NewLine}";
        //    if (ex.InnerException == null || ex.InnerException.GetType().Name == ex.GetType().Name)
        //    {
        //        return message;
        //    }
        //    return message + GetExceptionMessagesRecursive(ex.InnerException);
        //}
    }
}
