using System;
using ExpressionLibrary;

namespace Lab7Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Expression[] expressions =
            {
                new Expression(2, 5, 16),
                new Expression(1, 3, 12),
                new Expression(4, 8, -5),
                new Expression(3, 7, 20)
            };

            for (int i = 0; i < expressions.Length; i++)
            {
                try
                {
                    try
                    {
                        double result = expressions[i].CalculateExpression();

                        Console.WriteLine(
                            $"Object {i + 1}: Result = {result:F4}");
                    }
                    catch (InvalidLogarithmArgumentException ex)
                    {
                        Console.WriteLine(
                            $"Logarithm Error: {ex.Message}");

                        throw;
                    }
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine(
                        $"Division Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"General Error: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine(
                        "Processing of the current object completed.\n");
                }
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
