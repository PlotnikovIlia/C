using SimpleCalculator.Lib;

namespace SimpleCalculator.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestAdd()
        {
            DataService ds = new DataService();
            Assert.AreEqual(7, ds.Add(5, 2));
        }

        [TestMethod]
        public void TestSubtract()
        {
            DataService ds = new DataService();
            Assert.AreEqual(3, ds.Subtract(5, 2));
        }

        [TestMethod]
        public void TestMultiply()
        {
            DataService ds = new DataService();
            Assert.AreEqual(10, ds.Multiply(5, 2));
        }

        [TestMethod]
        public void TestDivide()
        {
            DataService ds = new DataService();
            Assert.AreEqual(2.5, ds.Divide(5, 2));
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void TestDivideByZero()
        {
            DataService ds = new DataService();
            ds.Divide(5, 0); // Ожидаем, что программа выдаст ошибку деления на ноль
        }

        [TestMethod]
        public void TestPower()
        {
            DataService ds = new DataService();
            Assert.AreEqual(25, ds.Power(5, 2));
        }

        [TestMethod]
        public void TestModulo()
        {
            DataService ds = new DataService();
            Assert.AreEqual(1, ds.Modulo(5, 2));
        }
    }
}