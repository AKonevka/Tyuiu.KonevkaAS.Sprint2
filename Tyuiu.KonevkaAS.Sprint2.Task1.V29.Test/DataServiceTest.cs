using Tyuiu.KonevkaAS.Sprint2.Task1.V29.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task1.V29.Test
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
            bool[] res = new bool[6];
            int a = 657;
            int b = 654;
            int c = 657;
            int d = 657;
            res = ds.GetLogicOperations(a, b, c, d);
            bool[] res2 = new bool[6];
            Assert.AreEqual(res2, res);
        }
    }
}