using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManagerPatterns.Adapter
{
    public interface IFileSystem
    {
        List<string> ListFiles();

        void ReadFile(string name);

        void WriteFile(string name);

        void DeleteFile(string name);
    }
}
