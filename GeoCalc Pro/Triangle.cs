using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    class Triangle : Figure {
        double _A, _B, _C;
        public override double GetArea() {
            return Math.Sqrt(((_A + _B + _C) / 2) * (((_A + _B + _C) / 2) - _A) * (((_A + _B + _C) / 2) - _B) * (((_A + _B + _C) / 2) - _C));
        }
        public override double GetPerimeter() {
            return (_A + _B + _C) / 2;
        }
        public override string GetInfo() {
            return "треугольник " + _Name + ", цветом " + _Color + " с соторнами A: " + _A + "; B: " + _B + "; C: " + _C + "; площадью: " + GetArea() + "; периметром: " + GetPerimeter() + "\n";
        }

        public double getA() {
            return _A;
        }
        public double getB() {
            return _B;
        }
        public double getC() {
            return _C;
        }
        public void setA(double A) {
            _A = A;
        }
        public void setB(double B) {
            _B = B;
        }
        public void setC(double C) {
            _C = C;
        }
    }
}
