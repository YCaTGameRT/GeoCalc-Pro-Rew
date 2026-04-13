using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro
{
    class Circle : Figure {
        double _Radius;
        public override double GetArea() {
            return _Radius * 3.14;
        }
        public override double GetPerimeter() {
            return 2 * _Radius * 3.14;
        }
        public override string GetInfo() {
            return "круг " + _Name + ", цветом " + _Color + " с радиусом: " + _Radius + "; площадью: " + GetArea() + "; периметром: " + GetPerimeter() + "\n";
        }

        public double getRadius() {
            return _Radius;
        }
        public void setRadius(double Radius) {
            _Radius = Radius;
        }
    }
}
