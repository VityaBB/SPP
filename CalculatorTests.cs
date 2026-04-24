using System;
using System.Threading.Tasks;
using TestingFramework.Attributes;
using TestingFramework.Assertions;
using TestingFramework.Context;
using TestProject;

namespace UnitTests
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator _calc = null!;

        [BeforeEach]
        public void Setup()
        {
            _calc = new Calculator();
        }

        [AfterEach]
        public void Teardown()
        {
            _calc = null!;
        }

        [TestMethod("Проверка сложения")]
        public void AddTest()
        {
            var result = _calc.Add(2, 3);
            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void SubtractTest()
        {
            Assert.AreEqual(2, _calc.Subtract(5, 3));
        }

        [TestMethod]
        public async Task AsyncAddTest()
        {
            var result = await _calc.SlowAddAsync(10, 20);
            Assert.AreEqual(30, result);
        }

        [TestMethod]
        public void DivideByZeroThrows()
        {
            Assert.Throws<DivideByZeroException>(() => _calc.Divide(1, 0));
        }

        [TestMethod]
        public void GreaterThanTest()
        {
            Assert.GreaterThan(10, 5);
        }
    }

    [TestClass]
    [SharedContext]
    public class SharedContextTests : IDisposable
    {
        [BeforeEach]
        public void SetupShared()
        {
            SharedTestContext.Set("counter", 0);
        }

        [TestMethod]
        public void Test1()
        {
            int val = SharedTestContext.Get<int>("counter");
            SharedTestContext.Set("counter", val + 1);
            Assert.AreEqual(1, SharedTestContext.Get<int>("counter"));
        }

        [TestMethod]
        public void Test2()
        {
            int val = SharedTestContext.Get<int>("counter");
            Assert.AreEqual(1, val); // от предыдущего теста
        }

        public void Dispose()
        {
            SharedTestContext.Clear();
        }
    }
}