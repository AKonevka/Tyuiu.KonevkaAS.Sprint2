using Tyuiu.KonevkaAS.Sprint2.Task6.V3.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task6.V3.Test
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
            String res = ds.FindDayName(2);
            Assert.AreEqual("Вторник", res);
        }
    }
}