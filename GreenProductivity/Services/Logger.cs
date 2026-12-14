using System;
using System.IO;

namespace GreenProductivity.Services
{
    public static class Logger
    {
        private static readonly string _logFile = "log.txt";

        public static void Log(string message)
        {
            try
            {
                // Записываем дату, время и текст ошибки в файл
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}";
                File.AppendAllText(_logFile, logEntry);
            }
            catch
            {
                // Если даже лог не записался, просто игнорируем, чтобы программа не упала
            }
        }
    }
}