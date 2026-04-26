using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO;

namespace task4
{
    public interface ITextReader
    {
        char[][] ReadTextFile(string filePath);
    }

    public class SmartTextReader : ITextReader
    {
        public char[][] ReadTextFile(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);
            char[][] result = new char[lines.Length][];

            for (int i = 0; i < lines.Length; i++)
            {
                result[i] = lines[i].ToCharArray();
            }

            return result;
        }
    }

    public class SmartTextChecker : ITextReader
    {
        private readonly ITextReader _realReader;

        public SmartTextChecker(ITextReader reader)
        {
            _realReader = reader;
        }

        public char[][] ReadTextFile(string filePath)
        {
            Console.WriteLine($"[LOG]: Спроба відкриття файлу {filePath}");
            char[][] data = _realReader.ReadTextFile(filePath);

            Console.WriteLine($"[LOG]: Файл прочитано успішно");

            int totalChars = 0;
            foreach (var row in data) totalChars += row.Length;

            Console.WriteLine($"[LOG]: Кількість рядків: {data.Length}");
            Console.WriteLine($"[LOG]: Загальна кількість символів: {totalChars}");
            Console.WriteLine($"[LOG]: Файл закрито");

            return data;
        }
    }

    public class SmartTextReaderLocker : ITextReader
    {
        private readonly ITextReader _realReader;
        private readonly Regex _filter;

        public SmartTextReaderLocker(ITextReader reader, string pattern)
        {
            _realReader = reader;
            _filter = new Regex(pattern);
        }

        public char[][] ReadTextFile(string filePath)
        {
            if (_filter.IsMatch(filePath))
            {
                Console.WriteLine($"[LOCKER]: Access denied to file: {filePath}!");
                return null;
            }

            return _realReader.ReadTextFile(filePath);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string publicFile = "publicfile.txt";
            string secretFile = "secretfile.txt";

            ITextReader reader = new SmartTextReader();
            reader = new SmartTextChecker(reader);
            reader = new SmartTextReaderLocker(reader, @"secret");

            Console.WriteLine("Спроба прочитати публічний файл:");
            reader.ReadTextFile(publicFile);

            Console.WriteLine("\nСпроба прочитати секретний файл:");
            reader.ReadTextFile(secretFile);
        }
    }
}
