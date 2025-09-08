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

            if (!LogMetadataProvider.Metadata.TryGetValue(logType, out var metadata))
                return;

            var line = $"{now:yyyy-MM-dd HH:mm:ss} {metadata.Label} {message}";

            using (var fs = new FileStream(logFullFilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
            using (var sw = new StreamWriter(fs, new UTF8Encoding(false)))
            {
                sw.WriteLine(line);
            }
        }
    }
}
