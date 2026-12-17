using System.Diagnostics.CodeAnalysis;

namespace lab2_tpo_lib
{
    public class Function
    {
        const double Eps = 1e-8;
        const double Pi = 3.14159265358979323846;
        const double TwoPi = 2 * Pi;
        const int MaxIter = 1000;
        public double Abs(double v) => v < 0 ? -v : v;
        public double Cos(double x)
        {
            x = x % TwoPi;
            if (x > Pi) x -= TwoPi;
            if (x < -Pi) x += TwoPi;
            double s = 1;
            double res = s;
            int n = 0;
            while(Abs(s) > Eps)
            {
                n += 1;
                if (n >= MaxIter) return res;
                s = s * (-(x * x)) / ((2 * n - 1) * (2 * n));
                res += s;
            }
            return res;
        }
        public double Sin(double x)
        {
            x = x % TwoPi;
            if (x > Pi) x -= TwoPi;
            if (x < -Pi) x += TwoPi;
            double s = x;
            double res = s;
            int n = 0;
            while (Abs(s) > Eps)
            {
                n += 1;
                if (n >= MaxIter) return res;
                s = s * (-(x * x)) / ((2 * n) * (2 * n + 1));
                res += s;
            }
            return res;
        }
        public double Atanh(double t)
        {
            double t2 = t * t;
            double term = t;
            int n = 1;
            double sum = t;
            const double Eps1 = 1e-17;
            while (Abs(term) > Eps1)
            {
                term *= t2;
                n = n + 2;
                sum = sum + (term / n);
            }
            return sum;
        }
        public double LnMantissa(double m)
        {
            double t = (m - 1) / (m + 1);
            return 2 * Atanh(t);
        }
        public double natLog(double x)
        {
            if (double.IsNaN(x)) return double.NaN;
            if (x == 0) return double.NegativeInfinity;
            if (x < 0) return double.NaN;
            if (double.IsPositiveInfinity(x)) return double.PositiveInfinity;
            if (x == 1) return 0;
            long bits = BitConverter.DoubleToInt64Bits(x);
            int rawExp = (int)((bits >>> 52) & 0x7FF);
            int k = rawExp - 1023;
            long mantissaBits = (bits & 0xFFFFFFFFFFFFFL) | (1023L << 52);
            double m = BitConverter.Int64BitsToDouble(mantissaBits);
            const double LN2 = 0.6931471805599453;
            double result = LnMantissa(m) + k * LN2;
            return result;
        }
        public double Sqrt(double x)
        {
            if (double.IsNaN(x)) return double.NaN;
            if (x == 0) return 0;
            if (x < 0) return double.NaN;
            if (double.IsPositiveInfinity(x)) return double.PositiveInfinity;
            if (x == 1) return 1;
            double y;
            if (x >= 1)
            {
                y = x / 2;
            }
            else
            {
                y = 1;
            }
            double term = 0;
            int n = 0;
            const int MaxIter = 100;
            while (Abs(y - term) > 1e-15 * term)
            {
                n += 1;
                if (n > MaxIter) return y;
                term = y;
                y = (y + x / y) / 2;
            }
            return y;
        }
        public double Example(double x)
        {
            if (x >= 0)
            {
                double result = Abs((Sin(x) * Sin(x)) - Cos(x));
                return result;
            }
            else
            {
                double result = natLog(Sin(x) + Sqrt(Cos(x)));
                return result;
            }
        }
    }
}
