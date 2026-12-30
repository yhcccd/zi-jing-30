using System;

namespace Hk30Game
{
    /// <summary>程序入口</summary>
    public static class Program
    {
        public static readonly string LogPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hk30Game", "debug.log");

        public static void Log(string msg)
        {
            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(LogPath));
                System.IO.File.AppendAllText(LogPath, DateTime.Now.ToString("HH:mm:ss.fff") + " " + msg + "\n");
            }
            catch { }
        }

        [STAThread]
        static void Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Log("UNHANDLED: " + e.ExceptionObject);
            try
            {
                Log("Main start");
                using var game = new Game1(args);
                game.Run();
                Log("Main exit normal");
            }
            catch (Exception ex)
            {
                Log("FATAL: " + ex);
                throw;
            }
        }
    }
}