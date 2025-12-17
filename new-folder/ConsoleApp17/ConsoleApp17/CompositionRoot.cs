using ConsoleApp17.Interfaces;
using ConsoleApp17.RuleEngine;
using ConsoleApp17.Rules;
using ConsoleApp17.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    public static class CompositionRoot
    {
        public static RuleProcessor Build()
        {
            IFileChecker fileChecker = new FileCheckerService();
            ILogChecker logChecker = new LogCheckerService();

            var fileRule = new FileRule(fileChecker);
            var logrule = new LogRule(logChecker);  

            return new RuleProcessor(fileRule, logrule);    
        }
    }
}
