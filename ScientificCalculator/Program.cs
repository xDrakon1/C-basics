using System;

namespace ScientificCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();

            Console.WriteLine("--- Testing Basic Arithmetic ---");
            Console.WriteLine($"5 + 3 = {calculator.Add(5, 3)}");
            Console.WriteLine($"5 - 3 = {calculator.Subtract(5, 3)}");
            Console.WriteLine($"5 * 3 = {calculator.Multiply(5, 3)}");
            Console.WriteLine($"5 / 3 = {calculator.Divide(5, 3)}");

            Console.WriteLine("\n--- Testing Scientific Functions ---");
            Console.WriteLine($"pow(2, 3) = {calculator.Power(2, 3)}");
            Console.WriteLine($"sqrt(25) = {calculator.Sqrt(25)}");
            Console.WriteLine($"sin(pi/2) = {calculator.Sin(Math.PI / 2)}");
            Console.WriteLine($"cos(pi) = {calculator.Cos(Math.PI)}");
            Console.WriteLine($"tan(pi/4) = {calculator.Tan(Math.PI / 4)}");
            Console.WriteLine($"log10(100) = {calculator.Log10(100)}");
            Console.WriteLine($"log(e^2) = {calculator.Log(Math.E * Math.E)}");


            Console.WriteLine("\n--- Testing Error Handling ---");
            try
            {
                calculator.Divide(5, 0);
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine($"Caught expected exception: {e.Message}");
            }

            try
            {
                calculator.Sqrt(-1);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Caught expected exception: {e.Message}");
            }

            try
            {
                calculator.Log10(-1);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Caught expected exception: {e.Message}");
            }

            try
            {
                calculator.Log(0);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine($"Caught expected exception: {e.Message}");
            }
        }
    }
}
