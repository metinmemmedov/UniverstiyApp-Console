using System;
using System.IO;

namespace UniversityEventsApp
{
    public static class FileLogger
    {
        private static readonly string LogFilePath = "events-log.txt";

        public static void Log(string operationName, string result)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operationName} | {result}";
                File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Log xətası]: Fayla yazmaq mümkün olmadı - {ex.Message}");
            }
        }
    }
}