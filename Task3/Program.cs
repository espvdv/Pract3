using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Enter folder path: ");
        string? path = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            Console.WriteLine("Folder not found");
            return;
        }

        string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);

        if (files.Length == 0)
        {
            Console.WriteLine("No files found");
            return;
        }

        FileInfo? largestFile = null;

        foreach (string file in files)
        {
            FileInfo info = new FileInfo(file);

            if (largestFile == null || info.Length > largestFile.Length)
            {
                largestFile = info;
            }
        }

        if (largestFile != null)
        {
            Console.WriteLine("Name: " + largestFile.Name);
            Console.WriteLine("Size: " + largestFile.Length + " bytes");
            Console.WriteLine("Path: " + largestFile.FullName);
        }
    }
}