using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;
using FileManagerPatterns.Adapter;

namespace FileManagerPatterns.Composite
{
    public class FileItem : FileSystemItem
    {
        private int size;

        public FileItem(string name, int size, IFileSystem fileSystem)
            : base(name, fileSystem)
        {
            this.size = size;
        }

        public override int GetSize()
        {
            return size;
        }

        public override void Display(int depth)
        {
            Console.WriteLine(new string('-', depth) + "File: " + Name);

            // использование адаптера
            fileSystem.ReadFile(Name);
        }
    }
}
