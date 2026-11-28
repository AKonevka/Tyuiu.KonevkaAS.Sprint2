using Tyuiu.KonevkaAS.Sprint2.Task4.V6.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task4.V6.Test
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
            double res = ds.Calculate(5, 8);
            Assert.AreEqual(5, res);
        }
    }
}