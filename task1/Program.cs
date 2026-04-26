using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace task1
{
    public class Logger
    {
        public virtual void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG]: {message}");
            Console.ResetColor();
        }

        public virtual void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR]: {message}");
            Console.ResetColor();
        }

        public virtual void Warn(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[WARN]: {message}");
            Console.ResetColor();
        }
    }

    public class FileWriter
    {
        private string _filePath;

        public FileWriter(string filePath)
        {
            _filePath = filePath;
        }

        public void Write(string text)
        {
            File.AppendAllText(_filePath, text);
        }

        public void WriteLine(string text)
        {
            File.AppendAllLines(_filePath, new[] { text });
        }
    }

    public class FileLoggerAdapter : Logger
    {
        private readonly FileWriter _fileWriter;

        public FileLoggerAdapter(FileWriter fileWriter)
        {
            _fileWriter = fileWriter;
        }

        public override void Log(string message)
        {
            _fileWriter.WriteLine($"[LOGFILE] {DateTime.Now}: {message}");
        }

        public override void Error(string message)
        {
            _fileWriter.WriteLine($"[ERRORFILE] {DateTime.Now}: {message}");
        }

        public override void Warn(string message)
        {
            _fileWriter.WriteLine($"[WARNFILE] {DateTime.Now}: {message}");
        }
    }

    class Program
    {
        static void TestLog(Logger logger)
        {
            logger.Log("Повідомлення");
            logger.Warn("Попередження");
            logger.Error("Помилка!");
        }

        static void Main(string[] args)
        {
            Logger consoleLogger = new Logger();
            TestLog(consoleLogger);

            FileWriter writer = new FileWriter("log.txt");
            Logger fileLogger = new FileLoggerAdapter(writer);

            Console.WriteLine("Запис здійснено У log.txt.");
            TestLog(fileLogger);
        }
    }
}
