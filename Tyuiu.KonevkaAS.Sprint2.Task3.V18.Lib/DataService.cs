using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.KonevkaAS.Sprint2.Task3.V18.Lib
{
    public class DataService : ISprint2Task3V18
    {
        public double Calculate(double x)
        {
            double y = 0;
          
            if (x > 1)
            {
                y = Math.Pow(x, 2) * Math.Pow((x + 1) / (x - 1), x);
            } else if (x == 0)
            {
                double x2 = Math.Pow(x, 2);
                y = (x2 - Math.Cos(x2) + 10) / (x2 - Math.Sin(x2) + 12);
            }
            else if (-22 < x && x < 2)
            {
                y = Math.Pow(1 + 1 / Math.Pow(x, 2), x);
            } else if (x < -22)
            {
                y = x + 10 * x - (1 / x);
            }
            y = Math.Round(y, 3);
            return y;
        }
    }
}
