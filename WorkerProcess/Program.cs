using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace WorkerProcess
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2) return;

            string command = args[0];

            try
            {
                switch (command)
                {
                    case "copy":
                        File.Copy(args[1], args[2], true);
                        break;

                    case "encrypt":
                    case "decrypt":
                        ExecuteCipher(args);
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
                Environment.Exit(1);
            }
        }

        static void ExecuteCipher(string[] args)
        {
            string sourcePath = args[1];
            string tablePath = args[2];
            string destPath = args.Length > 3 ? args[3] : sourcePath;
            bool isDecrypt = args[0] == "decrypt";

            var cipherTable = File.ReadLines(tablePath)
                .Select(line => line.Split(':'))
                .ToDictionary(parts => parts[isDecrypt ? 1 : 0][0],
                              parts => parts[isDecrypt ? 0 : 1][0]);

            string content = File.ReadAllText(sourcePath);
            char[] output = content.Select(c => cipherTable.ContainsKey(c) ? cipherTable[c] : c).ToArray();

            File.WriteAllText(destPath, new string(output));
        }
    }
}