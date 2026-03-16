using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManagerPatterns.Adapter
{
    public class LocalFileSystem : IFileSystem
    {
        public List<string> ListFiles()
        {
            Console.WriteLine("Local: listing files");
            return new List<string> { "file1.txt", "file2.txt" };
        }

        public void ReadFile(string name)
        {
            Console.WriteLine("Local: reading " + name);
        }

        public void WriteFile(string name)
        {
            Console.WriteLine("Local: writing " + name);
        }

        public void DeleteFile(string name)
        {
            Console.WriteLine("Local: deleting " + name);
        }
    }
}
