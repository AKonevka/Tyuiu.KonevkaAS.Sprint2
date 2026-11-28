using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.KonevkaAS.Sprint2.Task2.V12.Lib
{
    public class DataService : ISprint2Task2V12
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            bool isInside =
            (x >= 3 && x <= 5 && y >= 3 && y <= 4) ||
            (x >= 9 && x <= 12 && y >= 3 && y <= 4) ||
            (x >= 3 && x <= 12 && y >= 5 && y <= 7) ||
            (x == 13 && y >= 6 && y <= 8) ||
            (x >= 7 && x <= 12 && y == 8) ||
            (x >= 7 && x <= 8 && y >= 9 && y <= 12) ||
            (x >= 3 && x <= 6 && y == 11) ||
            (x >= 11 && x <= 12 && y >= 9 && y <= 12);
            if (isInside)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
