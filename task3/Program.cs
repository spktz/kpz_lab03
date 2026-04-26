using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3
{
    using System;

    namespace BridgePatternLab
    {
       
        public interface IRenderer
        {
            void RenderShape(string shapeName);
        }

        public class VectorRenderer : IRenderer
        {
            public void RenderShape(string shapeName)
            {
                Console.WriteLine($"Drawing {shapeName} as vectors (smooth lines).");
            }
        }

        public class RasterRenderer : IRenderer
        {
            public void RenderShape(string shapeName)
            {
                Console.WriteLine($"Drawing {shapeName} as pixels (raster graphics).");
            }
        }
        public abstract class Shape
        {
            protected IRenderer _renderer;

            protected Shape(IRenderer renderer)
            {
                _renderer = renderer;
            }

            public abstract void Draw();
        }

        public class Circle : Shape
        {
            public Circle(IRenderer renderer) : base(renderer) { }
            public override void Draw() => _renderer.RenderShape("Circle");
        }

        public class Square : Shape
        {
            public Square(IRenderer renderer) : base(renderer) { }
            public override void Draw() => _renderer.RenderShape("Square");
        }

        public class Triangle : Shape
        {
            public Triangle(IRenderer renderer) : base(renderer) { }
            public override void Draw() => _renderer.RenderShape("Triangle");
        }

        class Program
        {
            static void Main(string[] args)
            {
                IRenderer vector = new VectorRenderer();
                IRenderer raster = new RasterRenderer();

                Shape circle = new Circle(raster);
                Shape square = new Square(raster);
                Shape triangle = new Triangle(vector);

                circle.Draw();
                square.Draw();
                triangle.Draw();

                Shape rasterCircle = new Circle(vector);
                Console.WriteLine("\nЗміна способу рендеру:");
                rasterCircle.Draw();
            }
        }
    }
}
