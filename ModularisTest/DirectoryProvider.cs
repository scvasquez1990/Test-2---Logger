using System;
using System.Configuration;
using ModularisTest.Contracts;


namespace ModularisTest
{
    public class DirectoryProvider : IDirectoryProvider
    {
        private readonly string _logDir;
        private readonly string _currentDir;

        public DirectoryProvider()
        {
            _logDir =  ConfigurationManager.AppSettings["LogFileDirectory"];
            _currentDir = Environment.CurrentDirectory;
        }
        public string GetDirectory()
        {
            return string.IsNullOrWhiteSpace(_logDir) ? _currentDir : _logDir;
        }
    }
}
