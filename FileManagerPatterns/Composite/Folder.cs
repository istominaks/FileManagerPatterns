using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileManagerPatterns.Adapter;

namespace FileManagerPatterns.Composite
{
    public class Folder : FileSystemItem
    {
        private List<FileSystemItem> items = new List<FileSystemItem>();

        public Folder(string name, IFileSystem fileSystem)
            : base(name, fileSystem)
        {
        }

        public void Add(FileSystemItem item)
        {
            items.Add(item);
        }

        public override int GetSize()
        {
            int total = 0;

            foreach (var item in items)
            {
                total += item.GetSize();
            }

            return total;
        }

        public override void Display(int depth)
        {
            Console.WriteLine(new string('-', depth) + "Folder: " + Name);

            // адаптер используется тут
            var files = fileSystem.ListFiles();

            foreach (var file in files)
            {
                Console.WriteLine(new string('-', depth + 2) + "[FS] " + file);
            }

            foreach (var item in items)
            {
                item.Display(depth + 2);
            }
        }
    }
}
