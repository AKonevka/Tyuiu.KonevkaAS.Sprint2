using Tyuiu.KonevkaAS.Sprint2.Task5.V10.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task5.V10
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
            Console.WriteLine("*Задание #5                                                                     *");
            Console.WriteLine("*Вариант #10                                                                    *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                            *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                      *");
            Console.WriteLine("*Условие: Дата некоторого дня характеризуется тремя натуральными числами:       *");
            Console.WriteLine("g (год), m (порядковый номер месяца) и n (число). По заданным g, n и m          *");
            Console.WriteLine("определить дату предыдущего дня. Заданный год не является високосным.           *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                    *");
            Console.WriteLine("*********************************************************************************");
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
            int z = Convert.ToInt32(Console.ReadLine());

            String res = ds.FindDateOfPreviousDay(x, y, z);
            Console.WriteLine(res);
        }
    }
}
