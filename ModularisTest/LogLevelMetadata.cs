using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModularisTest
{
    public class LogLevelMetadata
    {
        public string Label { get; }
        public ConsoleColor Color { get; }

        public LogLevelMetadata(string label, ConsoleColor color)
        {
            Label = label;
            Color = color;
        }
    }
}
