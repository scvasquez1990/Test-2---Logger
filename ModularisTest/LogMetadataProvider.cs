using System;
using System.Collections.Generic;


namespace ModularisTest
{
    public static class LogMetadataProvider
    {
        public static readonly Dictionary<LogType, LogLevelMetadata> Metadata =
            new Dictionary<LogType, LogLevelMetadata>
            {
                [LogType.ErrorType] = new LogLevelMetadata ("Error", ConsoleColor.Red),
                [LogType.WarningType] = new LogLevelMetadata ("Warning", ConsoleColor.Yellow),
                [LogType.MessageType] = new LogLevelMetadata ("Message", ConsoleColor.White)
            };
    }
}
