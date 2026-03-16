using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManagerPatterns.Composite
{
    public class Folder : FileSystemItem
    {
        private List<FileSystemItem> items = new List<FileSystemItem>();

        public Folder(string name) : base(name)
        {
        }

        public void Add(FileSystemItem item)
        {
            items.Add(item);
        }

        public void Remove(FileSystemItem item)
        {
            items.Remove(item);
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

            foreach (var item in items)
            {
                item.Display(depth + 2);
            }
        }
    }
}
