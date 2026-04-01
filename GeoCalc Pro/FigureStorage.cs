using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    class FigureStorage {
        private Figure[] _figures;
        private int _have = 0;

        public FigureStorage() {
            _figures = new Figure[10];
        }
        public int GetHave() {
            return _have;
        }
        public void AddFigure(Figure f) {
            /*
            for (int i = 0; i < 10; i++) {
                if (_figures[i] == null) {
                    _figures[i] = f;
                    break;
                }
                else if (_figures[i] == null && i == 9) {
                    Console.Write("Ошибка! Массив полон\n");
                }
            }
            */
            if (_figures.Length <= _have) {
                Console.Write("Ошибка! Массив полон\n");
            }
            else {
                _figures[_have] = f;
                _have++;
            }
        }
        public Figure[] GetAll() {
            Figure[] tmp = new Figure[_have];
            for (int i = 0; i < _have; i++) {
                tmp[i] = _figures[i];
            }
            return tmp;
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
