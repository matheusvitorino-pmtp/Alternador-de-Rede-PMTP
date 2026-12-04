using System;
using System.IO;
using System.Text;

namespace AlternadorRedePMTP
{
    public static class Logger
    {
        private static readonly object SyncRoot = new object();

        public static void Info(string message)
        {
            Write("INFO", message);
        }

        public static void Error(string message)
        {
            Write("ERRO", message);
        }

        public static void Error(string message, Exception exception)
        {
            Write("ERRO", message + " :: " + exception);
        }

        public static void Ui(string message)
        {
            try
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "AlternadorRedePMTP");
                Directory.CreateDirectory(directory);
                string file = Path.Combine(directory, "ui-" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                lock (SyncRoot)
                {
                    File.AppendAllText(
                        file,
                        string.Format("{0:yyyy-MM-dd HH:mm:ss} {1}\r\n", DateTime.Now, message),
                        new UTF8Encoding(false));
                }
            }
            catch
            {
            }
        }

        private static void Write(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(AppConfig.LogDirectory);
                string file = Path.Combine(AppConfig.LogDirectory, "service-" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                lock (SyncRoot)
                {
                    File.AppendAllText(
                        file,
                        string.Format("{0:yyyy-MM-dd HH:mm:ss} [{1}] {2}\r\n", DateTime.Now, level, message),
                        new UTF8Encoding(false));
                }
            }
            catch
            {
            }
        }
    }
}
