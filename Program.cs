using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LogAnalyzerErrorFrequency
{
    public class LogEntry
    {
        public string Severity { get; private set; }
        public string Code { get; private set; }

        // Constructor parses a log line
        public LogEntry(string logLine)
        {
            Parse(logLine);
        }

        private void Parse(string line)
        {
            // Case-insensitive regex to match ERROR:code or WARN:code
            var match = Regex.Match(line, @"\b(ERROR|WARN):(\w+)", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                Severity = match.Groups[1].Value.ToUpper();
                Code = match.Groups[2].Value.ToUpper();
            }
            else
            {
                Severity = null;
                Code = null;
            }
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Code);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of log lines: ");
            int n = int.Parse(Console.ReadLine());

            List<LogEntry> entries = new List<LogEntry>();
            Dictionary<string, int> codeCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Log #{i + 1}: ");
                string logLine = Console.ReadLine();

                LogEntry entry = new LogEntry(logLine);
                if (entry.IsValid())
                {
                    entries.Add(entry);

                    if (!codeCounts.ContainsKey(entry.Code))
                        codeCounts[entry.Code] = 0;

                    codeCounts[entry.Code]++;
                }
            }

            if (codeCounts.Count == 0)
            {
                Console.WriteLine("\nNo valid error/warning codes found.");
                return;
            }

            Console.Write("\nEnter how many top codes to display (K): ");
            int k = int.Parse(Console.ReadLine());

            int total = codeCounts.Values.Sum();

            Console.WriteLine("\n--- Top Error/Warning Codes ---");
            foreach (var pair in codeCounts.OrderByDescending(p => p.Value).Take(k))
            {
                double percentage = (pair.Value * 100.0) / total;
                Console.WriteLine($"{pair.Key} : {pair.Value} occurrences ({percentage:F2}%)");
            }
        }
    }
}
