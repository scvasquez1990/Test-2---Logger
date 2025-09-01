
namespace ModularisTest.Contracts
{
    public interface ILogMessageStrategy
    {
        void LogMessage(string message, LogType logtype);
    }
}
