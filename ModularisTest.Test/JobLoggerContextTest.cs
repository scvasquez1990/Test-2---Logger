using ModularisTest.Contracts;
using ModularisTest.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ModularisTest.Test
{
    public class JobLoggerContextTest
    {

        private static void ResetSingleton()
        {
            typeof(JobLoggerService)
                .GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static)!
                .SetValue(null, null);
        }

        [Fact]
        public void Initialize_SingletonDesignPattern_SameInstance()
        {
            // Arrange
            var directoryProvider = new DirectoryProvider();
            var tempDir = directoryProvider.GetDirectory();
            
            var ctx1 = JobLoggerService.Initialize(new ILogMessageStrategy[]
            {
                new ConsoleLogger(),
                new FileLogger(directoryProvider) 
            });

            var ctx2 = JobLoggerService.Initialize(new ILogMessageStrategy[] { new ConsoleLogger() });
                
            Assert.Same(ctx1, ctx2);
        }

        [Fact]
        public void LogMessage_LinesMatchBetweenConsoleAnLine_LinesInTheConsoleAndFile()
        {
            // Arrange
            var directoryProvider = new DirectoryProvider();
            var tempDir = directoryProvider.GetDirectory();

            var originalOut = Console.Out;
            
            using var sw = new StringWriter();
            Console.SetOut(sw);

            // init (Console + File)
            var ctx = JobLoggerService.Initialize(new ILogMessageStrategy[]
            {
                new ConsoleLogger(),
                new FileLogger(directoryProvider)
            });

            // Act
            ctx.LogMessage("App started", LogType.MessageType);
            ctx.LogMessage("Heads up!", LogType.WarningType);
            ctx.LogMessage("Boom!", LogType.ErrorType);

            // Assert (compare console vs file)
            var consoleLines = sw.ToString()
                .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            var files = Directory.GetFiles(tempDir, "LogFile*.txt");
            Assert.Single(files);

            var logPath = files[0];

            var fileLines = File.ReadAllLines(logPath);
            Assert.Equal(fileLines.Length, consoleLines.Length);
            for (int i = 0; i < fileLines.Length; i++)
            {
                Assert.Equal(fileLines[i], consoleLines[i]);
            }
               
            Console.SetOut(originalOut);

            // delete the log file and folder
            try { if (logPath != null && File.Exists(logPath)) File.Delete(logPath); } catch { }
            try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, recursive: true); } catch { } 
        }

        [Fact]
        public void LogMessage_NullStrategies_Exception()
        {
            ResetSingleton();
            // Act + Assert
            var ex = Assert.Throws<ArgumentException>(() => JobLoggerService.Initialize(null!));
            Assert.Equal("strategies", ex.ParamName);
            Assert.Contains("Provide one or more strategies.", ex.Message);
        }

        [Fact]
        public void LogMessage_EmptyListStrategies_Exception()
        {
            ResetSingleton();
            var ex = Assert.Throws<ArgumentException>(() => JobLoggerService.Initialize(Array.Empty<ILogMessageStrategy>()));

            Assert.Equal("strategies", ex.ParamName);
            Assert.Contains("Provide one or more strategies.", ex.Message);
        }
    }
}
