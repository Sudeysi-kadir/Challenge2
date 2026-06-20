using Calculator.Console.Model;

namespace Calculator.Console.Input;

public class InputHandler
{
    public double GetInput(string message)
    {
        while (true)
        {
            System.Console.Write(message);
            string input = System.Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                System.Console.WriteLine("Input cannot be empty.");
                continue;
            }
            if (!double.TryParse(input, out double number))
            {
                System.Console.WriteLine("Please enter a number");
                continue;
            }
            return number;
        }
    }
}