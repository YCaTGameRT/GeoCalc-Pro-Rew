using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeoCalc_Pro {
    class Program {
        static void Main(string[] args) {
            FigureStorage fs = new FigureStorage();
            Figure[] trueFS = new Figure[10];
            int choose = 0;
            while (true) {
                Console.Write("Выберите:\n1 - Добавить фигуру\n2 - Показать все фигуры\n3 - Сравнить две фигуры\n4 - Посчитать стоимость материалов\n5 - Выход\n>>: ");
                choose = Convert.ToInt32(Console.ReadLine());
                if (choose == 1) {
                    Console.Write("Выберите фигуру\n1 - круг\n2 - прямоугольник\n3 - треугольник\n>>: ");
                    choose = Convert.ToInt32(Console.ReadLine());
                    if (choose == 1) {
                        double radius;
                        Circle tmp = new Circle();
                        Console.Write("Введите радиус\n>>: ");
                        radius = Convert.ToDouble(Console.ReadLine());
                        tmp.Radius = radius;
                        fs.AddFigure(tmp);
                    }
                    else if (choose == 2) {
                        double width, height;
                        Rectangle tmp = new Rectangle();
                        Console.Write("Введите ширину\n>>: ");
                        width = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите высоту\n>>: ");
                        height = Convert.ToDouble(Console.ReadLine());
                        tmp.Width = width;
                        tmp.Height = height;
                        fs.AddFigure(tmp);
                    }
                    else if (choose == 3) {
                        double a, b, c;
                        Triangle tmp = new Triangle();
                        Console.Write("Введите сторону A\n>>: ");
                        a = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите сторону B\n>>: ");
                        b = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите сторону C\n>>: ");
                        c = Convert.ToDouble(Console.ReadLine());
                        tmp.A = a;
                        tmp.B = b;
                        tmp.C = c;
                        fs.AddFigure(tmp);
                    }
                }
                else if (choose == 2) {
                    trueFS = fs.GetAll();
                    for (int i = 0; i < 10; i++) {
                        trueFS[i].GetInfo();
                    }
                }
                else if (choose == 3) {
                    int index1, index2;
                    Console.Write("Введите первый индекс\n>>: ");
                    index1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите второй индекс\n>>: ");
                    index2 = Convert.ToInt32(Console.ReadLine());
                    if (trueFS[index1] == trueFS[index2]) {
                        Console.Write("Они равны\n");
                    }
                    else if (trueFS[index1] > trueFS[index2]) {
                        Console.Write(trueFS[index1].GetInfo() + " больше\n");
                    }
                    else if (trueFS[index1] < trueFS[index2]) {
                        Console.Write(trueFS[index2].GetInfo() + " больше\n");
                    }
                }
                else if (choose == 4) {
                    double price;
                    Console.Write("Введите цену за кв.м.\n>>: ");
                    price = Convert.ToDouble(Console.ReadLine());
                    trueFS = fs.GetAll();
                    for (int i = 0; i < 10; i++) {
                        Console.Write(trueFS[i].GetInfo() + trueFS[i].CalculateMaterialCost(price));
                    }
                }
                else if (choose == 5) {
                    break;
                }
            }
        }
    }
}
