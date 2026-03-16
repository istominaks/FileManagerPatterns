using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileManagerPatterns.Adapter;

namespace FileManagerPatterns.Facade
{
    public class FileManagerFacade
    {
        private IFileSystem local;
        private IFileSystem cloud;

        public FileManagerFacade(IFileSystem local, IFileSystem cloud)
        {
            this.local = local;
            this.cloud = cloud;
        }

        public void BackupToCloud()
        {
            Console.WriteLine("Backup started");

            var files = local.ListFiles();

            foreach (var file in files)
            {
                cloud.WriteFile(file);
            }

            Console.WriteLine("Backup finished");
        }

        public void SyncFromCloud()
        {
            Console.WriteLine("Sync started");

            var files = cloud.ListFiles();

            foreach (var file in files)
            {
                local.WriteFile(file);
            }

            Console.WriteLine("Sync finished");
        }
    }
}
