using System;
using System.Diagnostics;
using System.IO;

namespace ProcessRunner
{
    class Program
    {
        static string workerPath = "WorkerProcess.exe";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Menu ProcessRunner ===");
                Console.WriteLine("1) Copy the file");
                Console.WriteLine("2) Encrypt the file");
                Console.WriteLine("3) Decrypt the file");
                Console.WriteLine("0) Entrance");
                Console.Write("\nSelect an item: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                string command = "";
                string arguments = "";
                string commandName = "";

                switch (choice)
                {
                    case "1":
                        commandName = "Copy to file";
                        command = "copy";
        
                        string src = Console.ReadLine();
                        Console.Write("Way to copy: ");
                        string dest = Console.ReadLine();
                        arguments = $"\"{command}\" \"{src}\" \"{dest}\"";
                        break;

                    case "2":
                    case "3":
                        bool isEnc = choice == "2";
                        commandName = isEnc ? "Encryption   " : "Decoding";
                        command = isEnc ? "encrypt" : "decrypt";

                        Console.Write("Шлях до файлу: ");
                        string fPath = Console.ReadLine();
                        Console.Write("Way to the table cipher:");
                        string tPath = Console.ReadLine();
                        Console.Write("Way to the result (Enter to change the original): ");
                        string rPath = Console.ReadLine();

                        arguments = $"\"{command}\" \"{fPath}\" \"{tPath}\"";
                        if (!string.IsNullOrEmpty(rPath)) arguments += $" \"{rPath}\"";
                        break;

                    default:
                        continue;
                }

                RunWorker(commandName, arguments);
            }
        }

        static void RunWorker(string commandName, string args)
        {
            string currentDir = AppContext.BaseDirectory;

            string workerPath = Path.Combine(currentDir, "WorkerProcess.exe");

            if (!File.Exists(workerPath))
            {
                workerPath = Path.GetFullPath(Path.Combine(currentDir, @"..\..\..\..\WorkerProcess\bin\Debug\net10.0\WorkerProcess.exe"));
            }

            if (!File.Exists(workerPath))
            {
                Console.WriteLine($"{workerPath}");
                Console.ReadLine();
                return;
            }


            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = workerPath,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using (Process proc = Process.Start(startInfo))
                {
                    proc.WaitForExit();

                    if (proc.ExitCode == 0)
                    {
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine($"{proc.ExitCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message}");
            }

            Console.WriteLine("Enter ");
            Console.ReadLine();
        }
    }
}
