using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManagerPatterns.Adapter
{
    public class CloudStorageAPI
    {
        public List<string> GetObjects()
        {
            Console.WriteLine("Cloud: get objects");
            return new List<string> { "cloud1.txt", "cloud2.txt" };
        }

        public void Download(string name)
        {
            Console.WriteLine("Cloud: download " + name);
        }

        public void Upload(string name)
        {
            Console.WriteLine("Cloud: upload " + name);
        }

        public void Remove(string name)
        {
            Console.WriteLine("Cloud: remove " + name);
        }
    }
}