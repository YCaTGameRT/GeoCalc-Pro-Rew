using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    class FigureStorage {
        private Figure[] _figures;

        public FigureStorage() {
            _figures = new Figure[10];
        }
        public void AddFigure(Figure f) {
            for (int i = 0; i < 10; i++) {
                if (_figures[i] == null) {
                    _figures[i] = f;
                    break;
                }
                else if (_figures[i] == null && i == 9) {
                    Console.Write("Ошибка! Массив полон.\n");
                }
            }
        }
        public Figure[] GetAll() {
            return _figures;
        }
        public double GetTotalArea() {
            double totalArea = 0;
            for (int i = 0; i < 10; i++) {
                totalArea += _figures[i].GetArea();
            }
            return totalArea;
        }
    }
}
