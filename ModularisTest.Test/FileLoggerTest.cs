using ModularisTest.Contracts;

namespace ModularisTest.Test
{
    public class FileLoggerTest
    {
        public class StubDirectoryProvider : IDirectoryProvider
        {
            public string GetDirectory()
            {
                return @"C:\StubDirectory\";
            }
        }

        [Fact]
        public void LogMessage_EmptyMessage_NotFileCreated()
        {
            // Arrange

            var stubDirectory = new StubDirectoryProvider();
            var expectedPath = stubDirectory.GetDirectory();
            var logger = new FileLogger(stubDirectory);
            
            // Act
            logger.LogMessage(null, LogType.MessageType);
            logger.LogMessage("", LogType.MessageType);

            // Assert
            Assert.False(File.Exists(expectedPath));
        }

        [Fact]
        public void LogMessage_MultipleLines_LinesInTheFile()
        {
            // Arrange
            var stubDirectory = new StubDirectoryProvider();
            var expectedPath = stubDirectory.GetDirectory();
            var logger = new FileLogger(stubDirectory);

            // Act
            logger.LogMessage("first", LogType.MessageType);
            logger.LogMessage("second", LogType.WarningType);
            logger.LogMessage("third", LogType.ErrorType);

            var files = Directory.GetFiles(expectedPath, "LogFile*.txt");
            Assert.Single(files);
            var logPath = files[0];

            // Assert
            var lines = File.ReadAllLines(logPath);
            Assert.Equal(3, lines.Length);
            Assert.Contains(lines, l => l.Contains("Message first"));
            Assert.Contains(lines, l => l.Contains("Warning second"));
            Assert.Contains(lines, l => l.Contains("Error third"));

            Directory.Delete(expectedPath, recursive: true);
        }

    }
}
