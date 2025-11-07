using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;

public class FileHelper<T>
{
    public List<T> ReadFromFiles(string path, Func<string, T> converter)
    {
        var result = new List<T>();
        try
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"File not found: {path}");
            }
            string[] lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    result.Add(converter(line));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Read Error] {ex.Message}");
        }
        return result;
    }
    public void WriteToFiles(string path, List<T> data)
    {
        try
        {
            File.WriteAllLines(path, data.ConvertAll(d => d.ToString()));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Write Error] {ex.Message}");
        }
    }
}
class Program
{
    static string inputFolder = "TaskFiles";
    static string outputFolder = "ProcessedFiles";
    static BlockingCollection<(string filename, string content)> taskQueue = new BlockingCollection<(string, string)>();
    static async Task Main(string[] args)
    {
        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine("Welcome to Multithreaded Task Processor");
        Console.WriteLine("Available files in TaskFiles folder:");
        string[] files = Directory.GetFiles(inputFolder, "*.txt");
        if (files.Length == 0)
        {
            Console.WriteLine("No files found to process");
        }
        for (int i = 0; i < files.Length; i++)
        {
            Console.WriteLine($"{i + 1} {Path.GetFileName(files[i])}");
        }
        Console.WriteLine("Enter the numbers of files to process (comma-separated):");
        string input = Console.ReadLine();
        string[] selections = input.Split(',');
        List<string> selectedFiles = new List<string>();
        foreach (var sel in selections)
        {     
 if (int.TryParse(sel.Trim(), out int index))
    {
        if (index >= 1 && index <= files.Length)
        {
            selectedFiles.Add(files[index - 1]); 
        }
    }
        }
        if (selectedFiles.Count == 0)
        {
            Console.WriteLine("No valid selections made.");
            return;
        }
        Console.WriteLine("Starting multithreaded processing...");
        Task readerTask = Task.Run(() => ReadFiles(selectedFiles));
        Task writetask = Task.Run(() => WriteFile());
        await Task.WhenAll(readerTask, writetask);
        Console.WriteLine("All tasks processed.");
    }
    static void ReadFiles(List<string> selectedFiles)
    {
        try
        {
            var fileHelper = new FileHelper<string>();
            
            foreach (var file in selectedFiles)
            {
                string fileName = Path.GetFileName(file);
                var lines = fileHelper.ReadFromFiles(file, line => line.Replace("Pending", "Completed"));
                foreach (var line in lines)
                {
                    taskQueue.Add((fileName,line));
                    Console.WriteLine($"[Reader] Processed: {line}");
                    
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Reader] Error: {ex.Message}");
        }
        finally
        {
            taskQueue.CompleteAdding();
        }
    }
    static void WriteFile()
    {
        try
        {
            var fileHelper = new FileHelper<string>();
            foreach (var item in taskQueue.GetConsumingEnumerable())
            {
                string outputpath = Path.Combine(outputFolder, "Processed_" + item.filename);
                fileHelper.WriteToFiles(outputpath, new List<string> { item.content });
                Console.WriteLine($"[Writer] Wrote:{item.content}");
                
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Writer] Error: {ex.Message}");

        }
    }
}
