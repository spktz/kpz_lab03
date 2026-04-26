using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Diagnostics;

namespace task6
{
    public abstract class LightNode
    {
        public abstract string OuterHtml();
    }

    public class LightTextNode : LightNode
    {
        private readonly string _text;
        public LightTextNode(string text) => _text = text;
        public override string OuterHtml() => _text;
    }

    public class LightElementInfo
    {
        public string TagName { get; }
        public string DisplayType { get; }
        public bool IsSelfClosing { get; }

        public LightElementInfo(string tagName, string displayType, bool isSelfClosing)
        {
            TagName = tagName;
            DisplayType = displayType;
            IsSelfClosing = isSelfClosing;
        }
    }

    public class FlyweightFactory
    {
        private readonly Dictionary<string, LightElementInfo> _info = new Dictionary<string, LightElementInfo>();

        public LightElementInfo GetInfo(string tag, string display, bool selfClose)
        {
            string key = $"{tag}_{display}_{selfClose}";
            if (!_info.ContainsKey(key))
            {
                _info[key] = new LightElementInfo(tag, display, selfClose);
            }
            return _info[key];
        }
    }

    public class LightElementNode : LightNode
    {
        private readonly LightElementInfo _info; 
        private readonly List<LightNode> _children = new List<LightNode>(); 

        public LightElementNode(LightElementInfo info) => _info = info;

        public void AddChild(LightNode node) => _children.Add(node);

        public override string OuterHtml()
        {
            string content = string.Join("", _children.Select(c => c.OuterHtml()));
            return $"<{_info.TagName}>{content}</{_info.TagName}>\n";
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            string url = "https://www.gutenberg.org/cache/epub/1513/pg1513.txt";

            Console.WriteLine("Завантаження...");

            using HttpClient client = new HttpClient();
            string bookText = await client.GetStringAsync(url);

            string[] lines = bookText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            FlyweightFactory factory = new FlyweightFactory();
            List<LightNode> document = new List<LightNode>();

            long memoryBefore = GC.GetTotalMemory(true);
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                LightElementInfo info;
                if (i == 0)
                    info = factory.GetInfo("h1", "block", false);
                else if (lines[i].Length < 20)
                    info = factory.GetInfo("h2", "block", false);
                else if (lines[i].StartsWith(" "))
                    info = factory.GetInfo("blockquote", "block", false);
                else
                    info = factory.GetInfo("p", "block", false);

                var node = new LightElementNode(info);
                node.AddChild(new LightTextNode(lines[i]));
                document.Add(node);
            }

            sw.Stop();
            long memoryAfter = GC.GetTotalMemory(true);

            Console.WriteLine($"Оброблено рядків: {document.Count}");
            Console.WriteLine($"Час обробки: {sw.ElapsedMilliseconds} мс");
            Console.WriteLine($"Зайнята пам'ять: {(memoryAfter - memoryBefore) / 1024.0 / 1024.0:F2} МБ");

            Console.WriteLine("\nПерші елементи верстки:");
            for (int i = 0; i < 50; i++)
            {
                Console.Write(document[i].OuterHtml());
            }

        }
    }
}