using Tyuiu.KonevkaAS.Sprint2.Task2.V12.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task2.V12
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
            Console.WriteLine("*Задание #2                                                                     *");
            Console.WriteLine("*Вариант #12                                                                    *");
            Console.WriteLine("*Выполнил: Коневка Алексей Станиславович | ПИНб-26-1                            *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                      *");
            Console.WriteLine("* Написать программу на, которая запрашивает целые значения с                   *");
            Console.WriteLine("клавиатуры и вычисляет находится ли точка с координатами X,Y                    *");
            Console.WriteLine("в заштрихованной области.                                                       *");
            Console.WriteLine("*********************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                                    *");
            Console.WriteLine("*********************************************************************************");
            
            int x = Convert.ToInt32(Console.ReadLine());
            int y = Convert.ToInt32(Console.ReadLine());
            bool res = ds.CheckDotInShadedArea(x, y);
            if (res)
            {
                Console.WriteLine("Точка находится в заштрихованной области.");
            } else
            {
                Console.WriteLine("Точка находится вне заштрихованной области.");
            }
        }
    }
}
