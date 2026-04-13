using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro
{
    class Rectangle : Figure {
        double _Width, _Height;
        public override double GetArea() {
            return _Width * _Height;
        }
        public override double GetPerimeter() {
            return (_Width + _Height) * 2;
        }
        public override string GetInfo() {
            return "прямоугольник " + _Name + ", цветом " + _Color + " с шириной: " + _Width + "; высотой: " + _Height + "; площадью: " + GetArea() + "; периметром: " + GetPerimeter() + "\n";
        }

        public double getWidth() {
            return _Width;
        }
        public double getHeight() {
            return _Height;
        }
        public void setWidth(double Width) {
            _Width = Width;
        }
        public void setHeight(double Height) {
            _Height = Height;
        }
    }
}
