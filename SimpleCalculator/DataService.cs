namespace SimpleCalculator.Lib
{
    public class DataService
    {
        public double Add(double a, double b) => a + b;

        public double Subtract(double a, double b) => a - b;

        public double Multiply(double a, double b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("На ноль делить нельзя!");
            return a / b;
        }

        public double Power(double a, double b) => Math.Pow(a, b);

        public double Modulo(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("На ноль делить нельзя!");
            return a % b;
        }
    }
}