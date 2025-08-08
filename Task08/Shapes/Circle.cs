using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task08.Shapes
{
    internal class Circle: IShape , ICircle
    {
        public double Radius { get; set; }
        private double area;
        public double Area
        {
            get { return Math.PI * Radius * Radius; }
            set { area = value; }
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle with radius {Radius} has an area of {Area}");
        }
    }
    
    
}
