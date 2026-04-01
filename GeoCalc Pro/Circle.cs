using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro
{
    class Circle : Figure {
        public double Radius;
        public override double GetArea() {
            return Radius * 3.14;
        }
        public override double GetPerimeter() {
            return 2 * Radius * 3.14;
        }
        public override string GetInfo() {
            return "круг " + Name + ", цветом " + Color + " с радиусом: " + Radius + "; площадью: " + GetArea() + "; периметром: " + GetPerimeter() + "\n";
        }
    }
}
