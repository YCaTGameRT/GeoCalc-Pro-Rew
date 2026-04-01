using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    abstract class Figure : ICostable {
        public string Color, Name;
        public abstract double GetArea();
        public abstract double GetPerimeter();
        public virtual string GetInfo() {
            return "крутой фигура, брат поверь мне наслово"; //плэйсхолдер
        }
        public double CalculateMaterialCost(double pricePerUnit) {
            return GetArea() * pricePerUnit;
        }
        public static bool operator >(Figure f1, Figure f2) {
            if (f1.GetArea() > f2.GetArea()) {
                return true;
            }
            else {
                return false;
            }
        }
        public static bool operator <(Figure f1, Figure f2) {
            if (f1.GetArea() < f2.GetArea()) {
                return true;
            }
            else {
                return false;
            }
        }
        public static double operator +(Figure f1, Figure f2) {
            double sum = f1.GetPerimeter() + f2.GetPerimeter();
            return sum;
        }
        public static bool operator ==(Figure f1, Figure f2) {
            if (f1?.GetArea() == f2?.GetArea()) {
                return true;
            }
            else {
                return false;
            }
        }
        public static bool operator !=(Figure f1, Figure f2) {
            if (f1?.GetArea() == f2?.GetArea()) {
                return false;
            }
            else {
                return true;
            }
        }
    }
}
