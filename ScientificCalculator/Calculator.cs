namespace ScientificCalculator
{
    public class Calculator
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return a / b;
        }

        public double Power(double a, double b)
        {
            return Math.Pow(a, b);
        }

        public double Sqrt(double a)
        {
            if (a < 0)
            {
                throw new ArgumentException("Cannot calculate the square root of a negative number.");
            }
            return Math.Sqrt(a);
        }

        public double Sin(double a)
        {
            return Math.Sin(a);
        }

        public double Cos(double a)
        {
            return Math.Cos(a);
        }

        public double Tan(double a)
        {
            return Math.Tan(a);
        }

        public double Log10(double a)
        {
            if (a <= 0)
            {
                throw new ArgumentException("Cannot calculate the logarithm of a non-positive number.");
            }
            return Math.Log10(a);
        }

        public double Log(double a)
        {
            if (a <= 0)
            {
                throw new ArgumentException("Cannot calculate the logarithm of a non-positive number.");
            }
            return Math.Log(a);
        }
    }
}
