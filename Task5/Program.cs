using System;
using System.IO;

class Program
{
    static int folderCount = 0;
    static int fileCount = 0;
    static long totalSize = 0;

    static string largestFileName = "";
    static long largestFileSize = 0;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть шлях до папки: ");
        string? rootPath = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(rootPath) || !Directory.Exists(rootPath))
        {
            Console.WriteLine("Папка не існує або шлях порожній.");
            return;
        }

        Analyze(rootPath);

        Console.WriteLine("\n=== РЕЗУЛЬТАТ АНАЛІЗУ ===");
        Console.WriteLine($"Folders: {folderCount}");
        Console.WriteLine($"Files: {fileCount}");
        Console.WriteLine($"Total size: {FormatSize(totalSize)}");
        Console.WriteLine($"Largest file: {largestFileName}");
    }

    static void Analyze(string path)
    {
        try
        {
            folderCount++;

            foreach (string file in Directory.GetFiles(path))
            {
                fileCount++;

                FileInfo fi = new FileInfo(file);
                totalSize += fi.Length;

                if (fi.Length > largestFileSize)
                {
                    largestFileSize = fi.Length;
                    largestFileName = fi.Name;
                }
            }

            foreach (string dir in Directory.GetDirectories(path))
            {
                Analyze(dir);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка доступу: {ex.Message}");
        }
    }

    static string FormatSize(long bytes)
    {
        double size = bytes;

        if (size < 1024)
            return $"{size} B";
        if (size < 1024 * 1024)
            return $"{size / 1024:F2} KB";
        if (size < 1024 * 1024 * 1024)
            return $"{size / (1024 * 1024):F2} MB";

        return $"{size / (1024.0 * 1024 * 1024):F2} GB";
    }
}