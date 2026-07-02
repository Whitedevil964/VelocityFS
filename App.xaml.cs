using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;

namespace RoboCopyApp
{
    public partial class App : System.Windows.Application
    {
        [STAThread]
        protected override void OnStartup(StartupEventArgs e)
        {
            if (e.Args.Length > 0)
            {
                // Run in CLI Mode
                RunCliMode(e.Args).GetAwaiter().GetResult();
                Environment.Exit(0);
            }
            else
            {
                // Normal GUI Mode
                var mainWindow = new MainWindow();
                mainWindow.Show();
            }
        }

        private async Task RunCliMode(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Usage: VelocityFS.exe <source> <destination> [options]");
                Console.WriteLine("Options:");
                Console.WriteLine("  --threads <n>    Number of concurrent threads");
                Console.WriteLine("  --mode <type>    Copy, Move, or Delete");
                Console.WriteLine("  --verify         Verify checksums after copy");
                return;
            }

            string source = args[0];
            string dest = args[1];
            
            // Parse Options
            int threads = Environment.ProcessorCount;
            TransferMode mode = TransferMode.Copy;
            bool verify = false;

            for (int i = 2; i < args.Length; i++)
            {
                if (args[i] == "--threads" && i + 1 < args.Length)
                {
                    int.TryParse(args[++i], out threads);
                }
                else if (args[i] == "--mode" && i + 1 < args.Length)
                {
                    Enum.TryParse(args[++i], true, out mode);
                }
                else if (args[i] == "--verify")
                {
                    verify = true;
                }
            }

            Console.WriteLine($"Starting CLI Transfer: {source} -> {dest}");
            Console.WriteLine($"Mode: {mode}, Threads: {threads}, Verify: {verify}");

            var engine = new TransferEngine();
            engine.LogMessage += (s, msg) => Console.WriteLine($"[LOG] {msg}");
            
            engine.ProgressChanged += (s, ev) => 
            {
                if (!ev.IsScanning)
                {
                    // Print progress every ~1 second or just simple console output to avoid spam
                    // We can rely on log messages for completion
                }
            };

            await engine.StartTransferAsync(source, dest, mode, threads, 1048576, 3, verify, new System.Collections.Generic.List<string>());
            
            Console.WriteLine("CLI Transfer Finished.");
        }
    }
}
