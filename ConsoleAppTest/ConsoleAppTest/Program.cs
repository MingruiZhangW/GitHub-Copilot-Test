namespace ConsoleAppTest;

public sealed class CalculatorApp
{
    public static void Run()
    {
        Console.WriteLine("Simple Calculator (type 'q' or 'quit' to exit)");
        while (true)
        {
            var left = ReadNumber("Enter the first number (or 'q' to quit): ");
            if (left is null) break;

            var op = ReadOperator("Enter an operator (+, -, *, /): ");
            if (op is null) break;

            var right = ReadNumber("Enter the second number: ");
            if (right is null) break;

            var result = op switch
            {
                "+" => left.Value + right.Value,
                "-" => left.Value - right.Value,
                "*" or "x" or "X" => left.Value * right.Value,
                "/" when right.Value != 0 => left.Value / right.Value,
                "/" => double.NaN,
                _ => double.NaN
            };

            if (op == "/" && right.Value == 0)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
            else
            {
                Console.WriteLine($"Result: {result}");
            }
            Console.WriteLine();
        }
        Console.WriteLine("Goodbye!");
    }

    private static double? ReadNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input is null) return null;
            input = input.Trim();
            if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase))
                return null;
            if (double.TryParse(input, out var number))
                return number;
            Console.WriteLine("Invalid number. Please try again.");
        }
    }

    private static string? ReadOperator(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input is null) return null;
            input = input.Trim();
            if (string.Equals(input, "q", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase))
                return null;
            if (input is "+" or "-" or "*" or "/" or "x" or "X")
                return input;
            Console.WriteLine("Invalid operator. Use +, -, *, or /.");
        }
    }
}

public static class Program
{
    public static void Main() => CalculatorApp.Run();
}
