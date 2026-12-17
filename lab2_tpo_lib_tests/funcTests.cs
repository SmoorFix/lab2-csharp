using Microsoft.VisualStudio.TestTools.UnitTesting;
using lab2_tpo_lib;
namespace lab2_tpo_lib_tests
{
    [TestClass]
    public class FunctionTests
    {
        private readonly Function _f = new Function();
        private const double Delta = 1e-6;

        // Sin
        [DataTestMethod]
        [DataRow(0.0)]
        [DataRow(1e-9)]
        [DataRow(Math.PI / 6)]
        [DataRow(Math.PI / 4)]
        [DataRow(Math.PI / 2)]
        [DataRow(Math.PI)]
        [DataRow(-Math.PI / 2)]
        [DataRow(3 * Math.PI)]
        [DataRow(100.0)]
        [DataRow(-100.0)]
        public void Sin_MatchesMath(double x)
        {
            Assert.AreEqual(Math.Sin(x), _f.Sin(x), Delta);
        }

        [TestMethod]
        public void Sin_IsOdd()
        {
            double x = 1.234;
            Assert.AreEqual(-_f.Sin(x), _f.Sin(-x), Delta);
        }

        [TestMethod]
        public void Sin_Periodic()
        {
            double x = 0.7;
            Assert.AreEqual(_f.Sin(x), _f.Sin(x + 2 * Math.PI), Delta);
        }

        // Cos
        [DataTestMethod]
        [DataRow(0.0)]
        [DataRow(1e-9)]
        [DataRow(Math.PI / 6)]
        [DataRow(Math.PI / 4)]
        [DataRow(Math.PI / 2)]
        [DataRow(Math.PI)]
        [DataRow(-Math.PI / 2)]
        [DataRow(3 * Math.PI)]
        [DataRow(100.0)]
        [DataRow(-100.0)]
        public void Cos_MatchesMath(double x)
        {
            Assert.AreEqual(Math.Cos(x), _f.Cos(x), Delta);
        }

        [TestMethod]
        public void Cos_IsEven()
        {
            double x = 1.234;
            Assert.AreEqual(_f.Cos(x), _f.Cos(-x), Delta);
        }

        [TestMethod]
        public void Cos_Periodic()
        {
            double x = 0.7;
            Assert.AreEqual(_f.Cos(x), _f.Cos(x + 2 * Math.PI), Delta);
        }

        [TestMethod]
        public void Sin2PlusCos2_IsOne()
        {
            double x = 0.9;
            double v = _f.Sin(x) * _f.Sin(x) + _f.Cos(x) * _f.Cos(x);
            Assert.AreEqual(1.0, v, Delta);
        }

        // natLog
        [DataTestMethod]
        [DataRow(1e-6)]
        [DataRow(0.1)]
        [DataRow(0.5)]
        [DataRow(1.0)]
        [DataRow(2.0)]
        [DataRow(Math.E)]
        [DataRow(10.0)]
        [DataRow(1000.0)]
        [DataRow(1e9)]
        public void NatLog_MatchesMath(double x)
        {
            Assert.AreEqual(Math.Log(x), _f.natLog(x), Delta);
        }

        [TestMethod]
        public void NatLog_Zero_IsNegativeInfinity()
        {
            Assert.AreEqual(double.NegativeInfinity, _f.natLog(0));
        }

        [TestMethod]
        public void NatLog_Negative_IsNaN()
        {
            Assert.IsTrue(double.IsNaN(_f.natLog(-1)));
        }

        [TestMethod]
        public void NatLog_NaN_IsNaN()
        {
            Assert.IsTrue(double.IsNaN(_f.natLog(double.NaN)));
        }

        [TestMethod]
        public void NatLog_PositiveInfinity_IsPositiveInfinity()
        {
            Assert.AreEqual(double.PositiveInfinity, _f.natLog(double.PositiveInfinity));
        }

        [TestMethod]
        public void NatLog_One_IsZero()
        {
            Assert.AreEqual(0.0, _f.natLog(1.0));
        }

        [TestMethod]
        public void NatLog_ProductRule()
        {
            double a = 2.5, b = 7.0;
            Assert.AreEqual(_f.natLog(a) + _f.natLog(b), _f.natLog(a * b), Delta);
        }

        // Sqrt
        [DataTestMethod]
        [DataRow(1e-6)]
        [DataRow(0.25)]
        [DataRow(0.5)]
        [DataRow(1.0)]
        [DataRow(2.0)]
        [DataRow(9.0)]
        [DataRow(1000.0)]
        [DataRow(1e9)]
        public void Sqrt_MatchesMath(double x)
        {
            Assert.AreEqual(Math.Sqrt(x), _f.Sqrt(x), Delta);
        }

        [TestMethod]
        public void Sqrt_Zero_IsZero()
        {
            Assert.AreEqual(0.0, _f.Sqrt(0.0));
        }

        [TestMethod]
        public void Sqrt_Negative_IsNaN()
        {
            Assert.IsTrue(double.IsNaN(_f.Sqrt(-4)));
        }

        [TestMethod]
        public void Sqrt_NaN_IsNaN()
        {
            Assert.IsTrue(double.IsNaN(_f.Sqrt(double.NaN)));
        }

        [TestMethod]
        public void Sqrt_PositiveInfinity_IsPositiveInfinity()
        {
            Assert.AreEqual(double.PositiveInfinity, _f.Sqrt(double.PositiveInfinity));
        }

        [TestMethod]
        public void Sqrt_Square_ReturnsOriginal()
        {
            double x = 3.7;
            Assert.AreEqual(x, _f.Sqrt(x * x), Delta);
        }

        // Atanh / LnMantissa
        [DataTestMethod]
        [DataRow(0.0)]
        [DataRow(0.1)]
        [DataRow(0.3)]
        [DataRow(-0.3)]
        public void Atanh_MatchesMath(double t)
        {
            Assert.AreEqual(0.5 * Math.Log((1 + t) / (1 - t)), _f.Atanh(t), Delta);
        }

        [DataTestMethod]
        [DataRow(1.0)]
        [DataRow(1.1)]
        [DataRow(1.5)]
        [DataRow(1.999)]
        public void LnMantissa_MatchesMath(double m)
        {
            Assert.AreEqual(Math.Log(m), _f.LnMantissa(m), Delta);
        }

        // Example
        [DataTestMethod]
        [DataRow(0.0)]
        [DataRow(Math.PI / 2)]
        [DataRow(3 * Math.PI / 2)] // в этой точке синус отрицательный
        public void Integration_AbsSin(double x)
        {
            Assert.AreEqual(Math.Abs(Math.Sin(x)), _f.Abs(_f.Sin(x)), Delta);
        }

        // 2. Стыковка Sqrt и Cos (только точки, где Cos(x) > 0)
        [DataTestMethod]
        [DataRow(0.0)]
        [DataRow(1.0)]
        public void Integration_SqrtCos(double x)
        {
            Assert.AreEqual(Math.Sqrt(Math.Cos(x)), _f.Sqrt(_f.Cos(x)), Delta);
        }

        // 3. Стыковка LnMantissa и natLog (логарифм от дробной части)
        [DataTestMethod]
        [DataRow(1.5)]
        [DataRow(3.5)] // natLog(3.5) = LnMantissa(1.75) + 1 * LN2
        public void Integration_NatLogMantissa(double x)
        {
            Assert.AreEqual(Math.Log(x), _f.natLog(x), Delta);
        }

        // 4. Главная функция: ветка x >= 0
        [DataTestMethod]
        [DataRow(0.0)]
        [DataRow(1.0)]
        [DataRow(Math.PI)]
        public void Integration_Example_Positive(double x)
        {
            double expected = Math.Abs(Math.Sin(x) * Math.Sin(x) - Math.Cos(x));
            Assert.AreEqual(expected, _f.Example(x), Delta);
        }

        // 5. Главная функция: ветка x < 0 (безопасные точки, где аргумент логарифма > 0)
        [DataTestMethod]
        [DataRow(-0.1)]
        [DataRow(-0.5)]
        public void Integration_Example_Negative(double x)
        {
            double expected = Math.Log(Math.Sin(x) + Math.Sqrt(Math.Cos(x)));
            Assert.AreEqual(expected, _f.Example(x), Delta);
        }
    }
}
