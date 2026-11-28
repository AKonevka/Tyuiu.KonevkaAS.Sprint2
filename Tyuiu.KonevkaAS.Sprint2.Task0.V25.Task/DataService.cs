using Tyuiu.KonevkaAS.Sprint2.Task0.V25.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task0.V25.Task
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            DataService ds = new DataService();
            bool[] res = new bool[0];
            res = ds.GetCompareOperations(205, 159);
        }
    }
}