using ConsoleApp17.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17.Rules
{
    public class LogRule
    {
        private readonly ILogChecker _logChecker;   
        public LogRule(ILogChecker logChecker)
        {
            _logChecker = logChecker;   
        }

        public bool Validate()
        {
            return true;
        }
    }
}
