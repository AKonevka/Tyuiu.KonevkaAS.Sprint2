using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.KonevkaAS.Sprint2.Task1.V29.Lib
{
    public class DataService : ISprint2Task1V29
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] result = new bool[]{
            (a == c) | (b > d),          
            (a != b) & (c >= d),         
            (b < a) || (a + b == c),     
            (a - b == 3) && (c != d),    
            !(b >= a),                   
            (a <= c) ^ (b > a)           
       };
            return result;
        }
    }
}
