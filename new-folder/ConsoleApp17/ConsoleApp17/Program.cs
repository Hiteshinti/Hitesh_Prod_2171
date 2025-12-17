using ConsoleApp17.RuleEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17
{
    public class Program
    {
        static void Main(string[] args)
        {

            //incoming File Status need to be capture 

            var processor = CompositionRoot.Build();
            processor.Execute();
        }
    }
}
