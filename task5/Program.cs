using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task5
{
    public abstract class LightNode
    {
        public abstract string OuterHtml();
        public abstract string InnerHtml();
    }

    public class LightTextNode : LightNode
    {
        private readonly string _text;
        public LightTextNode(string text) => _text = text;

        public override string OuterHtml() => _text;
        public override string InnerHtml() => _text;
    }

    public class LightElementNode : LightNode
    {
        public string TagName { get; }
        public string DisplayType { get; }
        public bool IsSelfClosing { get; }
        public List<string> CssClasses { get; } = new List<string>();

        private readonly List<LightNode> _children = new List<LightNode>();

        public LightElementNode(string tagName, string displayType, bool isSelfClosing)
        {
            TagName = tagName;
            DisplayType = displayType;
            IsSelfClosing = isSelfClosing;
        }

        public void AddChild(LightNode node) => _children.Add(node);
        public int ChildrenCount => _children.Count;
        public override string InnerHtml()
        {
            return string.Join("", _children.Select(child => child.OuterHtml()));
        }

        public override string OuterHtml()
        {
            string classes = CssClasses.Any() ? $" class=\"{string.Join(" ", CssClasses)}\"" : "";

            if (IsSelfClosing)
            {
                return $"<{TagName}{classes} />";
            }

            return $"<{TagName}{classes}>{InnerHtml()}</{TagName}>";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var section = new LightElementNode("section", "block", false);
            section.CssClasses.Add("container");

            var h2 = new LightElementNode("h2", "block", false);
            h2.AddChild(new LightTextNode("Список завдань:"));

            var ul = new LightElementNode("ul", "block", false);
            ul.CssClasses.Add("todo-list");

            string[] tasks = { "Сходити на зустріч", "Здати лабу", "Відпочити", "Попрацювати" };
            foreach (var task in tasks)
            {
                var li = new LightElementNode("li", "block", false);
                li.AddChild(new LightTextNode(task));
                ul.AddChild(li);
            }

            section.AddChild(h2);
            section.AddChild(ul);

            Console.WriteLine($"Кількість дочірніх елементів: {ul.ChildrenCount}");

            Console.WriteLine("\nOuterHTML секції:");
            Console.WriteLine(section.OuterHtml());

            Console.WriteLine("\n-InnerHTML списку (ul):");
            Console.WriteLine(ul.InnerHtml());

        }
    }
}
