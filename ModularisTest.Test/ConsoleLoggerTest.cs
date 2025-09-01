using ModularisTest.Strategies;


namespace ModularisTest.Test
{
    public class ConsoleLoggerTest
    {
        [Theory]
        [InlineData(LogType.ErrorType, "Error")]
        [InlineData(LogType.WarningType,"Warning")]
        [InlineData(LogType.MessageType, "Message")]
        public void LogMessage_CorrentMessageInConsole_ExpectedLabelAndMessage(LogType type, string expectedLabel)
        {
            var logger = new ConsoleLogger();
            var originalOut = Console.Out;

            /* logger.LogMessage("hello", type);
             Assert.Equal(expectedColor, Console.ForegroundColor);*/

            using var sw = new StringWriter();
            Console.SetOut(sw);

            logger.LogMessage("hello", type);

            var output = sw.ToString().TrimEnd();
            Assert.Contains(expectedLabel, output);
            Assert.Contains("hello", output);
        }

        [Fact]
        public void LogMessage_NullAndEmptyMessage_NothingInConsole()
        {
            var logger = new ConsoleLogger();
            var originalOut = Console.Out;
            
            using var sw = new StringWriter();
            Console.SetOut(sw);

            logger.LogMessage(null, LogType.MessageType);
            logger.LogMessage("", LogType.ErrorType);

            // nothing printed
            Assert.Equal(string.Empty, sw.ToString());
        }
    }
}
