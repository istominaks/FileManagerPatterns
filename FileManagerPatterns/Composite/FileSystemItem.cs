using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileManagerPatterns.Adapter;

namespace FileManagerPatterns.Composite
{
    public abstract class FileSystemItem
    {
        protected IFileSystem fileSystem;

        public string Name { get; set; }

        public FileSystemItem(string name, IFileSystem fileSystem)
        {
            Name = name;
            this.fileSystem = fileSystem;
        }

        public abstract int GetSize();

        public abstract void Display(int depth);
    }
}
