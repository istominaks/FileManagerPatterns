using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileManagerPatterns.Adapter
{
    public class CloudStorageAdapter : IFileSystem
    {
        private CloudStorageAPI cloud;

        public CloudStorageAdapter(CloudStorageAPI cloud)
        {
            this.cloud = cloud;
        }

        public List<string> ListFiles()
        {
            return cloud.GetObjects();
        }

        public void ReadFile(string name)
        {
            cloud.Download(name);
        }

        public void WriteFile(string name)
        {
            cloud.Upload(name);
        }

        public void DeleteFile(string name)
        {
            cloud.Remove(name);
        }
    }
}
