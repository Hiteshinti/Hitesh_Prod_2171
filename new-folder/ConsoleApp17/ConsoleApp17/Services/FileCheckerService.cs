using ConsoleApp17.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp17.Services
{
    public class FileCheckerService :IFileChecker
    {
        public bool FileAvailbility()
        {
            var creatTime = File.GetCreationTime(@"D:\Archive\kambo.txt");
            var archivaltime = File.GetLastWriteTime(@"D:\Archive\kambo.txt");

            return true;
        }
    }
}
