using System;
using System.IO;
using System.Runtime.InteropServices;

namespace KeyLogger
{
    class Logger
    {
        static void Main(string[] args)
        {
            string dest = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string destPath = Path.Combine(dest, "keylog.txt");

            // Create or append to the log file
            using (StreamWriter writer = new StreamWriter(destPath))
            {
                writer.WriteLine("Keylogger started at: " + DateTime.Now);
                writer.WriteLine("-------------------------------------");
            }

            // Start listening for keyboard input
            Console.WriteLine("Keylogger started. Press Ctrl+C to stop.");

            while (true)
            {
                // Read a key from the keyboard
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                // Log the key to the console and to the file
                Console.WriteLine($"Key pressed: {keyInfo.KeyChar}, Hex: 0x{((int)keyInfo.KeyChar):X}");
                LogKeyToFile(destPath, keyInfo);
            }
        }

        static void LogKeyToFile(string destPath, ConsoleKeyInfo keyInfo)
        {
            // Log the key to the file
            using (StreamWriter writer = new StreamWriter(destPath))
            {
                writer.WriteLine($"Key pressed: {keyInfo.KeyChar}, Hex: 0x{((int)keyInfo.KeyChar):X}");
            }
        }
    }
}