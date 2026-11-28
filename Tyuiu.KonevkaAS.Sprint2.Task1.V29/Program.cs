using Tyuiu.KonevkaAS.Sprint2.Task1.V29.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task1.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int a = 657;
            int b = 654;
            int c = 657;
            int d = 657;
            Console.Title = "Спринт #2 | Выполнил: Коневка А. С. | ПИНб-26-1";
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* Спринт #2                                                                     *");
            Console.WriteLine("* Тема: Создание итогового решения по спринту                                   *");
            Console.WriteLine("*Задание #0                                                                     *");
            Console.WriteLine("*Вариант #25                                                                    *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                            *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                      *");
            Console.WriteLine("* Написать программу из операций сравнений (==, !=, <, >, <=,                   *");
            Console.WriteLine(">=, последовательность можно чередовать, но использовать один раз в выражении)  *");
            Console.WriteLine("и логических операций (|, &, ||, &&, !, ^, последовательность операций не       *");
            Console.WriteLine("должна нарушаться), а также арифметических выражений, которая вернет логическую *");
            Console.WriteLine("последовательность(массив): (True, True, True, False, True, True), при a = 657, *");
            Console.WriteLine("b = 654, c = 657, d = 657                                                       *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                    *");
            Console.WriteLine("*********************************************************************************");
            bool[] res = new bool[0];
            res = ds.GetLogicOperations(a, b, c, d);

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine(res[i]);
            }


        }
    }
}
