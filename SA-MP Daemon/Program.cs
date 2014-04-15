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

        static void Main(string[] args)
        {
            if (args.Length == 0)
                Console.WriteLine("Usage: daemon.exe servername");
            else
            {
                Tail t = new Tail("server_log.txt", 1);

                t.Changed += t_Changed;

                t.Run();

                proc.StartInfo.FileName = args[0];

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
            Match fatal = Regex.Match(e.Line, "\\[.*?\\]\\sPHP Fatal error:(.*)", RegexOptions.IgnoreCase);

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
