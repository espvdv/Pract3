using System;
using System.IO;

class Program
{
    static void Main()
    {
        Console.Write("Enter folder path: ");
        string? path = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            Console.WriteLine("Folder not found");
            return;
        }

        string[] directories = Directory.GetDirectories(path);
        string[] files = Directory.GetFiles(path);

        Console.WriteLine("Folders:");
        foreach (string dir in directories)
        {
            Console.WriteLine(dir);
        }

        Console.WriteLine();
        Console.WriteLine("Files:");
        foreach (string file in files)
        {
            FileInfo info = new FileInfo(file);
            Console.WriteLine(file);
            Console.WriteLine("Size: " + info.Length + " bytes");
            Console.WriteLine("Created: " + info.CreationTime);
            Console.WriteLine();
        }
    }
}