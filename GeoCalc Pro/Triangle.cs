using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    class Triangle : Figure {
        public double A, B, C;
        public override double GetArea() {
            return Math.Sqrt(((A + B + C) / 2) * (((A + B + C) / 2) - A) * (((A + B + C) / 2) - B) * (((A + B + C) / 2) - C));
        }
        public override double GetPerimeter() {
            return (A + B + C) / 2;
        }
        public override string GetInfo() {
            return "треугольник " + Name + ", цветом " + Color + " с соторнами A: " + A + "; B: " + B + "; C: " + C + "; площадью: " + GetArea() + "; периметром: " + GetPerimeter() + "\n";
        }
    }
}
