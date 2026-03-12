// See https://aka.ms/new-console-template for more information
using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;

namespace MultiThreadFileProcessing
{
    // GENERIC FILE UTILITY CLASS
    public class GenericFileUtility<T>
    {
        public List<T> ReadFile(string path)
        {
            List<T> data = new List<T>();

            try
            {
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException("File not found: " + path);
                }

                string[] lines = File.ReadAllLines(path);

                foreach (string line in lines)
                {
                    data.Add((T)Convert.ChangeType(line, typeof(T)));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading file: " + ex.Message);
            }

            return data;
        }

        public void WriteFile(string path, List<T> data)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    foreach (T item in data)
                    {
                        writer.WriteLine(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error writing file: " + ex.Message);
            }
        }
    }

    // FILE PROCESSOR CLASS
    public class FileProcessor
    {
        private Queue<string> fileQueue = new Queue<string>();
        private List<string> processedData = new List<string>();

        private object lockObj = new object();

        GenericFileUtility<string> fileUtility = new GenericFileUtility<string>();

        public FileProcessor(List<string> files)
        {
            foreach (var file in files)
            {
                fileQueue.Enqueue(file);
            }
        }

        // THREAD 1 : READ FILES
        public void ReadFiles()
        {
            while (fileQueue.Count > 0)
            {
                string file;

                lock (lockObj)
                {
                    if (fileQueue.Count == 0)
                        return;

                    file = fileQueue.Dequeue();
                }

                Console.WriteLine("Reading File: " + file);

                List<string> data = fileUtility.ReadFile(file);

                foreach (var line in data)
                {
                    string processed = ProcessLine(line);

                    lock (lockObj)
                    {
                        processedData.Add(processed);
                    }
                }
            }
        }

        // PROCESSING METHOD
        private string ProcessLine(string line)
        {
            return line.ToUpper();
        }

        // THREAD 2 : WRITE FILE
        public void WriteFile()
        {
            Thread.Sleep(2000);

            lock (lockObj)
            {
                fileUtility.WriteFile("output.txt", processedData);
            }

            Console.WriteLine("Processed data written to output.txt");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<string> files = new List<string>()
            {
                "file1.txt",
                "file2.txt",
                "file3.txt"
            };

            EnsureFilesExist(files);

            FileProcessor processor = new FileProcessor(files);

            Thread readerThread = new Thread(processor.ReadFiles);
            Thread writerThread = new Thread(processor.WriteFile);

            readerThread.Start();
            writerThread.Start();

            readerThread.Join();
            writerThread.Join();

            Console.WriteLine("Processing Completed");
        }

        private static void EnsureFilesExist(List<string> files)
        {
            foreach (var file in files)
            {
                if (!File.Exists(file))
                {
                    File.WriteAllLines(file, new[] { "Sample line 1", "Sample line 2", "Sample line 3" });
                    Console.WriteLine("Created file: " + file);
                }
            }
        }
    }
}
