using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal static class Logger
    {
        private static readonly string logDirectory = "logs";
        public static event Action<string> LogMessage;

        public static void Syslog(string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logMessage = $"({timestamp}) {message}";
            Console.WriteLine(logMessage);
            LogMessage?.Invoke(logMessage);

            try
            {
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }

                string logFilePath = Path.Combine(logDirectory, $"{DateTime.Now:yyyy-MM-dd}.log");
                File.AppendAllText(logFilePath, logMessage + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[Logger] Failed to write log: {ex.Message}");
            }
        }
    }

}
