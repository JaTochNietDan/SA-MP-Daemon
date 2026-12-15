using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Timers;

namespace SA_MP_Daemon
{
    class Program
    {
        static Process proc = new Process();
        static int count = 0;
        static Timer timer = new Timer(5000);

        static Match DetectFatal(string line)
        {
            return Regex.Match(line, "\\[.*?\\]\\sPHP Fatal error:(.*)", RegexOptions.IgnoreCase);
        }

        static void Main(string[] args)
        {
            if (args.Length != 2 || args[0] != "--live")
            {
                Console.WriteLine("SA-MP Daemon | Offline log replay");
                Console.WriteLine("No server processes will be started.");
                int failures = 0;
                foreach (var line in new[] { "[18:10:00] Server started", "[18:10:01] PHP Fatal error: Sample A", "[18:10:02] PHP Fatal error: Sample B", "[18:10:03] PHP Fatal error: Sample C" })
                {
                    Console.WriteLine(line);
                    if (DetectFatal(line).Success)
                        Console.WriteLine(++failures >= 3 ? "  Stop: restart limit reached" : "  Would restart server");
                }
                return;
            }
            else
            {
                Directory.CreateDirectory("log");
                Tail t = new Tail("server_log.txt", 1);

                t.Changed += t_Changed;

                t.Run();

                proc.StartInfo.FileName = args[1];
                proc.StartInfo.UseShellExecute = false;

                proc.Start();

                timer.Elapsed += timer_Elapsed;
                timer.Start();

                Console.WriteLine("SA-MP Daemon is running...");
                Console.ReadLine();
            }
        }

        static void timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            count = 0;
        }

        private static void t_Changed(object sender, Tail.TailEventArgs e)
        {
            Match fatal = DetectFatal(e.Line);

            if(fatal.Success)
            {
                count++;

                Console.WriteLine("Fatal error detected..." + fatal.Groups[0].ToString());

                File.AppendAllText("log/FATAL_ERROR_" + DateTime.Today.ToString("dd_MMMM_yyyy") + ".log", fatal.Groups[0].ToString() + "\r\n");

                proc.Kill();

                if (count >= 3)
                    Environment.Exit(0);
                else
                    proc.Start();
            }
        }
    }
}
