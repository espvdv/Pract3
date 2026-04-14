using System;
using System.IO;

class Program
{
    static void Main()
    {
        int lineCount = 0;
        int wordCount = 0;
        int charCount = 0;

        using (StreamReader reader = new StreamReader("story.txt"))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                lineCount++;
                charCount += line.Length;
                string[] words = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                wordCount += words.Length;
            }
        }

        using (StreamWriter writer = new StreamWriter("report.txt"))
        {
            writer.WriteLine("Lines: " + lineCount);
            writer.WriteLine("Words: " + wordCount);
            writer.WriteLine("Characters: " + charCount);
        }
    }
}