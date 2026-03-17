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
            Console.WriteLine("=== COMPOSITE + ADAPTER ===");

            // создаем ОДИН адаптер
            CloudStorageAPI cloudApi = new CloudStorageAPI();
            IFileSystem fileSystem = new CloudStorageAdapter(cloudApi);

            // передаем его в компоновщик
            Folder root = new Folder("Root", fileSystem);

            FileItem file1 = new FileItem("file1.txt", 10, fileSystem);
            FileItem file2 = new FileItem("file2.txt", 20, fileSystem);

            Folder subFolder = new Folder("Docs", fileSystem);
            subFolder.Add(new FileItem("doc1.txt", 5, fileSystem));

            root.Add(file1);
            root.Add(file2);
            root.Add(subFolder);

            root.Display(1);

            Console.WriteLine("Total size: " + root.GetSize());

            Console.WriteLine();
            Console.WriteLine("=== FACADE ===");

            IFileSystem local = new LocalFileSystem();

            FileManagerFacade facade = new FileManagerFacade(local, fileSystem);

            facade.BackupToCloud();
        }
    }
}