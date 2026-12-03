// Тема: Лабораторна робота №3.
// Програмування обчислювальних процесів, що розгалужуються
// Виконала студентка Чухно К. Р.
// Факультет ІТ, курс 2, група 6.04.G20.010.25.1
// Варіант 11
//
// ОПИС ПРОГРАМИ:
// Обчислення функції F = f(a, b, c, x):
//   F = a*x^2 + b^2*x,      якщо c < 0 і b != 0   (гілка 1)
//   F = (x + a) / (x + c),  якщо c > 0 і b = 0    (гілка 2)
//   F = x / c,              в інших випадках      (гілка 3)
// Задачу розв'язано двома способами:
//   1) повним оператором розгалуження if else;
//   2) короткими операторами розгалуження if.
// Вхід:  дійсні числа a, b, c, x (вводяться з клавіатури)
// Вихід: номер обраної гілки і значення F для кожного способу

using System;
using System.Text;

namespace Lab_3_if
{
    class Program
    {
        static void Main(string[] args)
        {
            // щоб українські літери нормально виводились
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            double a, b, c, x;
            double F1 = 0, F2 = 0;   // результат першого і другого способу
            int n1, n2;              // номер обраної гілки

            Console.WriteLine("Лабораторна робота №3, варіант 11");
            Console.WriteLine("Виконала: Чухно К. Р., група 6.04.G20.010.25.1");
            Console.WriteLine("Дата і час запуску: " + DateTime.Now);
            Console.WriteLine();
            Console.WriteLine("Введіть чотири дійсні числа");
            Console.WriteLine("(дробову частину пишіть через кому)");
            Console.Write("a = ");
            a = Convert.ToDouble(Console.ReadLine());
            Console.Write("b = ");
            b = Convert.ToDouble(Console.ReadLine());
            Console.Write("c = ");
            c = Convert.ToDouble(Console.ReadLine());
            Console.Write("x = ");
            x = Convert.ToDouble(Console.ReadLine());

            // Спосіб 1: повний оператор розгалуження if else
            if (c < 0 && b != 0)
            {
                n1 = 1;
                F1 = a * x * x + b * b * x;
            }
            else if (c > 0 && b == 0)
            {
                n1 = 2;
                F1 = (x + a) / (x + c);
            }
            else
            {
                n1 = 3;
                F1 = x / c;
            }

            // Спосіб 2: короткі оператори if (без else)
            n2 = 0;
            if (c < 0 && b != 0)
            {
                n2 = 1;
                F2 = a * x * x + b * b * x;
            }
            if (c > 0 && b == 0)
            {
                n2 = 2;
                F2 = (x + a) / (x + c);
            }
            if (n2 == 0)   // жодна з перших двох умов не виконалась
            {
                n2 = 3;
                F2 = x / c;
            }

            Console.WriteLine();
            Console.WriteLine("Спосіб 1 (повний if else):");
            Console.WriteLine("  Обрана гілка № " + n1);
            // при діленні на нуль double дає нескінченність або NaN
            if (double.IsInfinity(F1) || double.IsNaN(F1))
                Console.WriteLine("  F не існує (ділення на нуль)");
            else
                Console.WriteLine("  F = " + F1);

            Console.WriteLine("Спосіб 2 (короткий if):");
            Console.WriteLine("  Обрана гілка № " + n2);
            if (double.IsInfinity(F2) || double.IsNaN(F2))
                Console.WriteLine("  F не існує (ділення на нуль)");
            else
                Console.WriteLine("  F = " + F2);

            Console.WriteLine();
            Console.Write("Для завершення програми натисніть <Enter>");
            Console.ReadLine();
        }
    }
}
