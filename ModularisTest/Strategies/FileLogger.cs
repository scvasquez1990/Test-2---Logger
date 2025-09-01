using ModularisTest.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;


namespace ModularisTest
{
    public class FileLogger : ILogMessageStrategy
    {
        private readonly IDirectoryProvider _directoryProvider;

        private static readonly Dictionary<LogType, string> LabelMap =
           new Dictionary<LogType, string>
           {
               [LogType.ErrorType] = "Error",
               [LogType.WarningType] = "Warning",
               [LogType.MessageType] = "Message"
           };

        public FileLogger(IDirectoryProvider directoryProvider)
        {
            _directoryProvider = directoryProvider;
        }
        public void LogMessage(string message, LogType logType)
        {
            if (message == null || message.Length == 0)
            {
                return;
            }

            message = message.Trim();

            var logFolder = _directoryProvider.GetDirectory();

            var now = DateTime.Now;
            var stamp = now.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture);
            var logFileName = $"LogFile{stamp}.txt";

            var logFullFilePath = Path.Combine(logFolder, logFileName);

            Directory.CreateDirectory(logFolder);

            var line = $"{now:yyyy-MM-dd HH:mm:ss} {LabelMap[logType]} {message}";

            using (var fs = new FileStream(logFullFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
            using (var sw = new StreamWriter(fs, new UTF8Encoding(false)))
            {
                sw.WriteLine(line);
            }
        }
    }
}
