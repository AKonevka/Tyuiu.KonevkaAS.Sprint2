using Tyuiu.KonevkaAS.Sprint2.Task4.V6.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task4.V6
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
            Console.WriteLine("*Задание #4                                                                     *");
            Console.WriteLine("*Вариант #6                                                                     *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                            *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                      *");
            Console.WriteLine("*Посчитать выражение с помощью тернарного оператора                             *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                    *");
            Console.WriteLine("*********************************************************************************");

            double x = Convert.ToDouble(Console.ReadLine());
            double y = Convert.ToDouble(Console.ReadLine());

            double z = ds.Calculate(x, y);
            Console.WriteLine(z);
        }
    }
}
