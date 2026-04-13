using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GeoCalc_Pro {
    class Program {
        static void Main(string[] args) {
            FigureStorage fs = new FigureStorage();
            int choose = 0;
            while (true) {
                Console.Write("Выберите:\n1 - Добавить фигуру\n2 - Показать все фигуры\n3 - Сравнить две фигуры\n4 - Посчитать стоимость материалов\n5 - Выход\n>>: ");
                choose = Convert.ToInt32(Console.ReadLine());
                if (choose == 1) {
                    Console.Write("Выберите фигуру\n1 - круг\n2 - прямоугольник\n3 - треугольник\n>>: ");
                    choose = Convert.ToInt32(Console.ReadLine());
                    if (choose == 1) {
                        double radius;
                        string color, name;
                        Circle tmp = new Circle();
                        Console.Write("Введите радиус\n>>: ");
                        radius = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите цвет\n>>: ");
                        color = Console.ReadLine();
                        Console.Write("Введите имя\n>>: ");
                        name = Console.ReadLine();
                        tmp.setRadius(radius);
                        tmp.setColor(color);
                        tmp.setName(name);
                        fs.AddFigure(tmp);
                        Console.Write("Фигура успешно добавленна\n\n");
                    }
                    else if (choose == 2) {
                        double width, height;
                        string color, name;
                        Rectangle tmp = new Rectangle();
                        Console.Write("Введите ширину\n>>: ");
                        width = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите высоту\n>>: ");
                        height = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите цвет\n>>: ");
                        color = Console.ReadLine();
                        Console.Write("Введите имя\n>>: ");
                        name = Console.ReadLine();
                        tmp.setWidth(width);
                        tmp.setHeight(height);
                        tmp.setColor(color);
                        tmp.setName(name);
                        fs.AddFigure(tmp);
                        Console.Write("Фигура успешно добавленна\n\n");
                    }
                    else if (choose == 3) {
                        double a, b, c;
                        string color, name;
                        Triangle tmp = new Triangle();
                        Console.Write("Введите сторону A\n>>: ");
                        a = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите сторону B\n>>: ");
                        b = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите сторону C\n>>: ");
                        c = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Введите цвет\n>>: ");
                        color = Console.ReadLine();
                        Console.Write("Введите имя\n>>: ");
                        name = Console.ReadLine();
                        tmp.setA(a);
                        tmp.setB(b);
                        tmp.setC(c);
                        tmp.setColor(color);
                        tmp.setName(name);
                        fs.AddFigure(tmp);
                        Console.Write("Фигура успешно добавленна\n\n");
                    }
                }
                else if (choose == 2) {
                    var trueFS = fs.GetAll();
                    for (int i = 0; i < fs.GetHave(); i++) {
                        Console.Write(trueFS[i].GetInfo());
                    }
                    Console.Write("\n");
                }
                else if (choose == 3) {
                    var trueFS = fs.GetAll();
                    int index1, index2;
                    for (int i = 0; i < fs.GetHave(); i++)
                    {
                        Console.Write((i + 1) + ". " + trueFS[i].GetInfo());
                    }
                    Console.Write("Введите первый индекс\n>>: ");
                    index1 = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите второй индекс\n>>: ");
                    index2 = Convert.ToInt32(Console.ReadLine());
                    if (trueFS[index1 - 1] == trueFS[index2 - 1]) {
                        Console.Write("Они равны\n\n");
                    }
                    else if (trueFS[index1 - 1] > trueFS[index2 - 1]) {
                        Console.Write(trueFS[index1 - 1].GetInfo() + "больше\n\n");
                    }
                    else if (trueFS[index1 - 1] < trueFS[index2 - 1]) {
                        Console.Write(trueFS[index2 - 1].GetInfo() + "больше\n\n");
                    }
                }
                else if (choose == 4) {
                    var trueFS = fs.GetAll();
                    double price;
                    Console.Write("Введите цену за кв.м.\n>>: ");
                    price = Convert.ToDouble(Console.ReadLine());
                    trueFS = fs.GetAll();
                    for (int i = 0; i < fs.GetHave(); i++) {
                        Console.Write(trueFS[i].GetInfo() + "Стоимость материаллов: " + trueFS[i].CalculateMaterialCost(price) + "\n");
                    }
                    Console.Write("\n");
                }
                else if (choose == 5) {
                    break;
                }
            }
        }
    }
}
