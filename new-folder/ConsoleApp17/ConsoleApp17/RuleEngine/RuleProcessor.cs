using ConsoleApp17.Interfaces;
using ConsoleApp17.Rules;
using ConsoleApp17.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17.RuleEngine
{
    public class RuleProcessor
    {
        private readonly FileRule _fileRule;
        private readonly LogRule _logRule;

        public RuleProcessor(FileRule fileRule, LogRule logRule)
        {
            _fileRule = fileRule;   
            _logRule = logRule; 
        }

        public bool Execute()
        {
            if(!_fileRule.Validate())
                 return false;
            if(!_logRule.Validate())
                 return false;

            return true;    
        }
     
    }
}
