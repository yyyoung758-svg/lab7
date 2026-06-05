using System;

namespace ExpressionLibrary
{
    public class Expression
    {
        private double a;
        private double c;
        private double d;

        public double A => a;
        public double C => c;
        public double D => d;

        public Expression(double a, double c, double d)
        {
            this.a = a;
            this.c = c;
            this.d = d;
        }

        public double CalculateLog(double value)
        {
            if (value <= 0)
            {
                throw new InvalidLogarithmArgumentException(
                    $"Cannot calculate lg({value}).");
            }

            return Math.Log10(value);
        }

        public double CalculateExpression()
        {
            double denominator = a * a - 1;

            if (denominator == 0)
            {
                throw new DivideByZeroException(
                    "Denominator equals zero.");
            }

            double logPart = CalculateLog(d / 4);

            return (2 * c - logPart) / denominator;
        }
    }
}
