// using System;
// using System.Collections.Concurrent;
// using System.Collections.Generic;
// using System.IO;
// using System.Threading;
// namespace MultiThreadingFileProcessor
// {
//     public class FileHelper<T>
//     {
//         public List<T> ReadFromFile(string path, Func<string, T> converter)
//         {
//             var result = new List<T>();
//             try
//             {
//                 using (StreamReader reader = new StreamReader(path))
//                 {
//                     string line;
//                     while ((line = reader.ReadLine()) != null)
//                     {
//                         result.Add(converter(line));
//                     }
//                 }
//             }
//             catch (FileNotFoundException)
//             {
//                 Console.WriteLine($"FileNotFound:{path}");
//             }
//             catch (IOException ex)
//             {
//                 Console.WriteLine($"IO error reading File {path}:{ex.Message}");
//             }
//             return result;
//         }
//         public void WriteToFile(string path, IEnumerable<T> data)
//         {
//             try
//             {
//                 using (StreamWriter writer = new StreamWriter(path))
//                 {
//                     foreach (var item in data)
//                     {
//                         writer.Write(item?.ToString());

//                     }
//                 }
//             }
//             catch (IOException ex)
//             {
//                 Console.WriteLine($"IO error writing file {path}:{ex.Message}");
//             }
//         }
//         class Program
//         {
//             static ConcurrentQueue<string> sharedQueue = new ConcurrentQueue<string>();
//             static List<string> inputFiles = new List<string> { "file1.txt", "file2.txt", "file3.txt" };
//             static string outputFile = "processed_output.txt";

//             static void Main(string[] args)
//             {
//                 Thread readerthread = new Thread(ReadFiles);
//                 Thread writerthread = new Thread(WriteFiles);
//                 readerthread.Start();
//                 writerthread.Start();
//                 readerthread.Join();
//                 writerthread.Join();
//                 Console.WriteLine("File processing Completed");

//             }
//             static void ReadFiles()
//             {
//                 var fileHelper = new FileHelper<string>();
//                 foreach (var file in inputFiles)
//                 {
//                     var lines = fileHelper.ReadFromFile(file, line => line.ToUpper());
//                     foreach (var line in lines)
//                     {
//                         sharedQueue.Enqueue(line);
//                     }
//                 }
//             }
//             static void WriteFiles()
//             {
//                 var fileHelper = new FileHelper<string>();
//                 var outputLines = new List<string>();
//                 while (true)
//                 {
//                     if (sharedQueue.IsEmpty)
//                     {
//                         Thread.Sleep(500);
//                     }
//                     while (sharedQueue.TryDequeue(out string line))
//                     {
//                         outputLines.Add(line);
//                     }
//                     if (Thread.CurrentThread.ThreadState == ThreadState.WaitSleepJoin && sharedQueue.IsEmpty)
//                     {
//                         break;
//                     }

//                 }
//                  fileHelper.WriteToFile(outputFile, outputLines);
//             }
//         }
//     }
// }