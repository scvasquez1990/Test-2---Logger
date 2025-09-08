using ModularisTest.Contracts;
using System;
using System.Collections.Generic;

namespace ModularisTest.Strategies
{
    public class ConsoleLogger : ILogMessageStrategy
    {
        public void LogMessage(string message, LogType logType)
        {
            if (message == null || message.Length == 0)
            {
                return;
            }

            if (!LogMetadataProvider.Metadata.TryGetValue(logType, out var metadata))
                return;

            Console.ForegroundColor = metadata.Color;

            var now = DateTime.Now;
            var line = $"{now:yyyy-MM-dd HH:mm:ss} {metadata.Label} {message}";
            Console.WriteLine(line);

            Console.ResetColor();
        }
    }
}
