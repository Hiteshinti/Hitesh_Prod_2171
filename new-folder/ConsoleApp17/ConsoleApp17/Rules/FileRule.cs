using ConsoleApp17.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17.Rules
{
    public class FileRule
    {
        private readonly IFileChecker _fileChecker; 
        public FileRule(IFileChecker fileChecker)
        {
            _fileChecker = fileChecker;
        }

        public bool Validate()
        {
            return _fileChecker.FileAvailbility();

        }
    }
}
