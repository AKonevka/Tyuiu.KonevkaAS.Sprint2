using Tyuiu.KonevkaAS.Sprint2.Task2.V12.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task2.V12.Test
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
            bool res = ds.CheckDotInShadedArea(5, 3);
            Assert.AreEqual(true, res);
        }
    }
}