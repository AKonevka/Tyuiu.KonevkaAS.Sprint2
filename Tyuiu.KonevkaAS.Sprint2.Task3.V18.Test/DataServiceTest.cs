using Tyuiu.KonevkaAS.Sprint2.Task3.V18.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task3.V18.Test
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
            double x = ds.Calculate(5);
            Assert.AreEqual(5, x);
        }
    }
}