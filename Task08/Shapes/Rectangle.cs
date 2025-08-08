using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08.Shapes
{
    internal class Rectangle : IShape, IRectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }
        private double area;
        public double Area
        {
            get { return Width * Height; }
            set { area = value; }
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle with width {Width} and height {Height} has an area of {Area}");
        }
    }
   
}
