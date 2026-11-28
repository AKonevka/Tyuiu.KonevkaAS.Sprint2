using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.KonevkaAS.Sprint2.Task5.V10.Lib
{
    public class DataService : ISprint2Task5V10
    {
        public string FindDateOfPreviousDay(int g, int m, int n)
        {
          String res = "";
            if (n > 1)
            {
                n--;
            }
            else 
            {
                switch (m)
                {
                    case 1: 
                        g--;
                        m = 12;
                        n = 31;
                        break;

                    case 3: 
                        m = 2;
                        n = 28;
                        break;

                    case 5:
                    case 7:
                    case 10:
                    case 12: 
                        m--;
                        n = 30;
                        break;

                    default: 
                        m--;
                        n = 31;
                        break;



                }
                

            }
            String num = Convert.ToString(n);
            String mun = Convert.ToString(m);
            String god = Convert.ToString(g);
            res = num + " " + mun + " " + god;
            return (res);
        }
    }
}
