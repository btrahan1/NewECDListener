using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMFileWatcherCore
{
    public static class LogFileInfo
    {
        /// <summary>
        /// Get the name of the SM Log file currently in use
        /// </summary>
        /// <param name="watchDirectory">Directory the file will be in</param>
        /// <returns>full file path, if it exists. otherwise, returns null</returns>
        public static string GetCurrentLogFilePath(string watchDirectory)
        {
            string[] searchResults = Directory.GetFiles(watchDirectory, "Messages*.log", SearchOption.TopDirectoryOnly);
            if (searchResults.Length > 0)
            {
                return searchResults[0];
            }
            return null;
        }

        public static long GetLogFileLength(string filePath)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            return fileInfo.Length;
        }
    }
}
