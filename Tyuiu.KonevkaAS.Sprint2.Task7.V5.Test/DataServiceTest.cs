using Tyuiu.KonevkaAS.Sprint2.Task7.V5.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task7.V5.Test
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
            bool res = ds.CheckDotInShadedArea(7, 4);
            Assert.AreEqual(true, res);
        }
    }
}