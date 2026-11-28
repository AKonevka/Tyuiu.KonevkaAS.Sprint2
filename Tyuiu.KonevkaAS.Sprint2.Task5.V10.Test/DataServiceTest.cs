using Tyuiu.KonevkaAS.Sprint2.Task5.V10.Lib;
namespace Tyuiu.KonevkaAS.Sprint2.Task5.V10.Test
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
            string res = ds.FindDateOfPreviousDay(2021, 5, 25);
            Assert.AreEqual("2021524", res);
        }
    }
}