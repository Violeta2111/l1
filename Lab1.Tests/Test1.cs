using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab1;  // або заміни на свій namespace із Program.cs

namespace Lab1.Tests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestGetFullMinutes()
        {
            // Вхідні дані
            int seconds = 550;

            // Очікуваний результат
            int expected = 9;

            // Виклик методу з основної програми
            int actual = Program.GetFullMinutes(seconds);

            // Перевірка
            Assert.AreEqual(expected, actual, "Метод повертає неправильний результат.");
        }
    }
}
