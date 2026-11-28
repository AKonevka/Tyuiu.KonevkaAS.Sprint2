using Tyuiu.KonevkaAS.Sprint2.Task3.V18.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task3.V18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Коневка А. С. | ПИНб-26-1";
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* Спринт #2                                                                     *");
            Console.WriteLine("* Тема: Создание итогового решения по спринту                                   *");
            Console.WriteLine("*Задание #3                                                                     *");
            Console.WriteLine("*Вариант #18                                                                    *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                            *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                      *");
            Console.WriteLine("* Написать программу, которая вычисляет требуемое значение функции              *");
            Console.WriteLine("Y с использованием вложенных оператор if-else, где пользователь вводит значение *");
            Console.WriteLine("переменной X с клавиатуры. Округлить полученное значение до трех знаков         *");
            Console.WriteLine("после запятой;                                                                  *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                    *");
            Console.WriteLine("*********************************************************************************");

            double x = Convert.ToDouble(Console.ReadLine());
            double y = ds.Calculate(x);
            Console.WriteLine(y);
        }
    }
}
