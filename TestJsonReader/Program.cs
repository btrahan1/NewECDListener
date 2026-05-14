using System;
using System.IO;

namespace TestJsonReader
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\support\remote\RPOS-remote-clients-log-20260514_012.json";

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            Console.WriteLine($"Reading file: {filePath}");
            Console.WriteLine("Looking for Unlocks, SignIn, and Sign out messages...\n");

            int matchCount = 0;
            int totalLines = 0;

            string[] keywords = new string[] { "SignIn", "Sign out", "Unlock", "\"SourceContext\":\"TOUCH_ACTIVITY\"" };

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    totalLines++;
                    bool matched = false;
                    foreach (var kw in keywords)
                    {
                        if (line.Contains(kw, StringComparison.OrdinalIgnoreCase))
                        {
                            matched = true;
                            break;
                        }
                    }

                    if (matched)
                    {
                        matchCount++;
                        Console.WriteLine($"[MATCH {matchCount}] {line}");
                        Console.WriteLine();
                    }
                }
            }

            Console.WriteLine("---------------------------------------------");
            Console.WriteLine($"Finished. Found {matchCount} matches out of {totalLines} lines.");
        }
    }
}
