using ModularisTest.Contracts;
using System;
using System.Collections.Generic;

namespace ModularisTest.Strategies
{
    public class ConsoleLogger : ILogMessageStrategy
    {
        private static readonly Dictionary<LogType, string> LabelMap =
           new Dictionary<LogType, string>
           {
               [LogType.ErrorType] = "Error",
               [LogType.WarningType] = "Warning",
               [LogType.MessageType] = "Message"
           };
        public void LogMessage(string message, LogType logType)
        {
            if (message == null || message.Length == 0)
            {
                return;
            }

            switch (logType)
            {
                case LogType.ErrorType:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;

                case LogType.WarningType:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;

                case LogType.MessageType:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;

                default:
                    break;
            }

            var now = DateTime.Now;
            var line = $"{now:yyyy-MM-dd HH:mm:ss} {LabelMap[logType]} {message}";
            Console.WriteLine(line);
        }
    }
}
