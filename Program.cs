using System;

namespace calculator
{
    class Program
    {
        static void Main(string[] args)
        {

            Calculator calculator = new Calculator();
            Console.WriteLine("select operator");

            while (true)
            {
                string? userInput = Console.ReadLine();

                if (string.Equals(userInput, "q", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(userInput, "exit", StringComparison.OrdinalIgnoreCase))

                {
                    Console.WriteLine("exit");
                    break;
                }
                (double a, double b)? values = GetUserInput();

                double a = values!.Value.a;
                double b = values!.Value.b;

                (double, double)? GetUserInput()
                {
                    Console.WriteLine("Enter number");
                    string? inputA = Console.ReadLine();

                    Console.WriteLine("Enter second number");
                    string? inputB = Console.ReadLine();

                    bool validA = double.TryParse(inputA, out double a);
                    bool validB = double.TryParse(inputB, out double b);

                    if (!validA || !validB)
                    {
                        return null;
                    }
                    return (a, b);
                }
                switch (userInput)
                {
                    case "+":
                        Console.WriteLine($"Sum of {a} + {b} = {calculator.Add(a, b)}");
                        break;
                    case "-":
                        Console.WriteLine($"Sum of{a}-{b}={calculator.Subtract(a, b)}");
                        break;
                    case "/":
                        Console.WriteLine($"Sum of {a}/{b}={calculator.Divide(a, b)}");
                        break;
                    case "*":
                        Console.WriteLine($"Sum of {a}*{b}={calculator.Multiply(a, b)}");
                        break;
                    default:
                        break;
                }
            }
        }
    }
}