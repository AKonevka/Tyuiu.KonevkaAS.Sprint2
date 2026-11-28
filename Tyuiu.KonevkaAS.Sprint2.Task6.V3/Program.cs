using Tyuiu.KonevkaAS.Sprint2.Task6.V3.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task6.V3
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
            Console.WriteLine("*Задание #6                                                                     *");
            Console.WriteLine("*Вариант #3                                                                     *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                            *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                      *");
            Console.WriteLine("*Условие: Составить программу, которая в зависимости от порядкового номера дня  *");
            Console.WriteLine("недели (1, 2, …, 7) выводит на экран его название (понедельник,                 *");
            Console.WriteLine("вторник, …, воскресенье).                                                       *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                    *");
            Console.WriteLine("*********************************************************************************");

            int x = Convert.ToInt32(Console.ReadLine());
            string res = ds.FindDayName(x);
            Console.WriteLine(res);

        }
    }
}
