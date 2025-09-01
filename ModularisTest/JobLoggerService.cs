using ModularisTest.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ModularisTest
{
    public class JobLoggerService
    {
        //singlenton pattern 
        private static JobLoggerService _instance;
        private static readonly object _lock = new object();

        private readonly List<ILogMessageStrategy> _logMessageStrategies;

        private JobLoggerService(IEnumerable<ILogMessageStrategy> logMessageStrategies)
        {
            if (logMessageStrategies == null)
            {
                throw new ArgumentNullException(nameof(logMessageStrategies));
            }

            _logMessageStrategies = logMessageStrategies.ToList();

            if (_logMessageStrategies.Count == 0)
            {
                throw new ArgumentException("At least one logging strategy is required.", nameof(logMessageStrategies));
            }
               
        }
        // Initialize once
        public static JobLoggerService Initialize(IEnumerable<ILogMessageStrategy> strategies)
        {
            if (_instance == null)
            {
                if (strategies == null || !strategies.Any())
                {
                    throw new ArgumentException("Provide one or more strategies.", nameof(strategies));
                }
                    

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new JobLoggerService(strategies);
                    }
                        
                }
            }
            return _instance; // return existing or newly created instance
        }

        public void LogMessage(string message, LogType logType)
        {
            foreach (var strategy in _logMessageStrategies)
            {
                try
                {
                    strategy.LogMessage(message, logType);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[{DateTime.UtcNow:O}] Logging failed in {strategy.GetType().Name}: {ex}");
                }
                
            }     
        }

    }
}
