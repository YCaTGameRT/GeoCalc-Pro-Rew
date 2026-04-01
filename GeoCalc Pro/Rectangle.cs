using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro
{
    class Rectangle : Figure {
        public double Width, Height;
        public override double GetArea() {
            return Width * Height;
        }
        public override double GetPerimeter() {
            return (Width + Height) * 2;
        }
        public override string GetInfo() {
            return "прямоугольник " + Name + ", цветом " + Color + " с шириной: " + Width + "; высотой: " + Height + "; площадью: " + GetArea() + "; периметром: " + GetPerimeter() + "\n";
        }
    }
}
