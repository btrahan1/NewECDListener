using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using SMFileWatcherCore.Reporters;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SMFileParsingCore;

namespace ECDFileWatchTester
{
    class Program
    {
        static void Main(string[] args)
        {
            string watchDir = ConfigurationManager.AppSettings.Get("WatchDirectory");
            WriteLines("Watching directory:", watchDir);
            SMFileDirectReporter reporter = new SMFileDirectReporter(watchDir);
            reporter.OnLogLines += Reporter_OnLogLines;
            reporter.OnTouchActivity += Reporter_OnTouchActivity;

            reporter.StartReporting();

            Console.ReadLine();

            reporter.StopReporting();
            reporter.OnLogLines -= Reporter_OnLogLines;
            reporter.OnTouchActivity -= Reporter_OnTouchActivity;
        }

        private static void Reporter_OnTouchActivity(List<TouchActivityMessage> messages)
        {
            Task.Run(() =>
            {
                foreach (TouchActivityMessage message in messages)
                {
                    WriteLines($"Node {message.NodeID}", message.MessageText);
                }
            });
        }

        private static void Reporter_OnLogLines(string[] lines)
        {
            WriteLines(lines);
        }

        private static void WriteLines(params string[] lines)
        {
            List<string> nextList = new List<string>
            {
                DateTime.Now.ToString("hh:mm:ss:ff")
            };
            foreach (var line in lines)
                nextList.Add(line);
            nextList.Add(string.Empty);
            
            WriteToConsole(nextList.ToArray());
            WriteToFile(nextList.ToArray());
        }

        private static void WriteToConsole(string[] lines)
        {
            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }
            Console.WriteLine(string.Empty);
        }

        private static void WriteToFile(string[] lines)
        {
            File.AppendAllLines(Environment.CurrentDirectory + "\\log.txt", lines);
        }
    }
}
