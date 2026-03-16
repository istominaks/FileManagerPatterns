using System;
using FileManagerPatterns.Composite;
using FileManagerPatterns.Adapter;
using FileManagerPatterns.Facade;

namespace FileManagerPatterns
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== COMPOSITE ===");

            Folder root = new Folder("Root");

            FileItem file1 = new FileItem("file1.txt", 10);
            FileItem file2 = new FileItem("file2.txt", 20);

            Folder subFolder = new Folder("Docs");
            subFolder.Add(new FileItem("doc1.txt", 5));

            root.Add(file1);
            root.Add(file2);
            root.Add(subFolder);

            root.Display(1);

            Console.WriteLine("Total size: " + root.GetSize());

            Console.WriteLine();
            Console.WriteLine("=== ADAPTER + FACADE ===");

            IFileSystem local = new LocalFileSystem();

            CloudStorageAPI cloudApi = new CloudStorageAPI();
            IFileSystem cloud = new CloudStorageAdapter(cloudApi);

            FileManagerFacade facade = new FileManagerFacade(local, cloud);

            facade.BackupToCloud();
            facade.SyncFromCloud();
        }
    }
}