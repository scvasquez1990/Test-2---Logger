
using ModularisTest;
using ModularisTest.Contracts;
using ModularisTest.Strategies;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           // 1) Initialize ONCE with the strategies you want
            var ctx1 = JobLoggerService.Initialize(new ILogMessageStrategy[]
            {
                new ConsoleLogger(),
                new FileLogger(new DirectoryProvider()) // optionally: new FileLogger(@"C:\logs", "AppLog")
            });

            // 2) (Optional) Prove it’s a singleton
            var ctx2 = JobLoggerService.Initialize(new ILogMessageStrategy[] { new ConsoleLogger() });
            Console.WriteLine(object.ReferenceEquals(ctx1, ctx2)
                ? "Singleton OK (same instance)."
                : "Singleton BROKEN (different instances).");

            // 3) Use it
            ctx1.LogMessage("App started", LogType.MessageType);
            ctx1.LogMessage("Heads up!", LogType.WarningType);
            ctx1.LogMessage("Boom!", LogType.ErrorType);
        }
    }
}
