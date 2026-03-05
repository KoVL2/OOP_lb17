using lb_17;
using System;

namespace lb_17
{
    class Fraction : Pair
    {
        private long numerator;
        private long denominator;

        public Fraction(long numerator, long denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменник не може дорівнювати 0");
            this.numerator = numerator;
            this.denominator = denominator > 0 ? denominator : -denominator;
            if (denominator < 0) this.numerator = -numerator;
            Reduce();
        }

        private void Reduce()
        {
            long gcd = GCD(Math.Abs(numerator), denominator);
            numerator /= gcd;
            denominator /= gcd;
        }

        private long GCD(long a, long b)
        {
            while (b != 0)
            {
                long temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public override Pair Add(Pair other)
        {
            if (other is Fraction f)
            {
                long newNum = this.numerator * f.denominator + f.numerator * this.denominator;
                long newDen = this.denominator * f.denominator;
                return new Fraction(newNum, newDen);
            }
            throw new ArgumentException("Несумісні типи");
        }

        public override Pair Subtract(Pair other)
        {
            if (other is Fraction f)
            {
                long newNum = this.numerator * f.denominator - f.numerator * this.denominator;
                long newDen = this.denominator * f.denominator;
                return new Fraction(newNum, newDen);
            }
            throw new ArgumentException("Несумісні типи");
        }

        public override Pair Multiply(Pair other)
        {
            if (other is Fraction f)
            {
                long newNum = this.numerator * f.numerator;
                long newDen = this.denominator * f.denominator;
                return new Fraction(newNum, newDen);
            }
            throw new ArgumentException("Несумісні типи");
        }

        public override Pair Divide(Pair other)
        {
            if (other is Fraction f)
            {
                long newNum = this.numerator * f.denominator;
                long newDen = this.denominator * f.numerator;
                return new Fraction(newNum, newDen);
            }
            throw new ArgumentException("Несумісні типи");
        }

        public override string ToString()
        {
            if (denominator == 1) return numerator.ToString();
            return $"{numerator}/{denominator}";
        }

        public static Fraction Parse(string s)
        {
            var parts = s.Split('/');
            if (parts.Length == 1 && long.TryParse(parts[0], out long num))
                return new Fraction(num, 1);
            else if (parts.Length == 2 && long.TryParse(parts[0], out long n) && long.TryParse(parts[1], out long d))
                return new Fraction(n, d);
            throw new FormatException("Неправильний формат дробу");
        }
    }
}