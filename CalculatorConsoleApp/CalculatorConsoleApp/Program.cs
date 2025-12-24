using CaltulatorConsoleApp.Helpers;
using System;

namespace CalculatorConsoleApp
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Mini Calculator");
            Console.WriteLine("Type 'help' to see available commands.\n");

            var parser = new CommandParser();

            MainLoop(parser);

        }

        private static void MainLoop(CommandParser parser)
        {
            while (true)
            {
                Console.Write("/C>");
                string input = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(input)) continue;

                if (input.ToLower() == "exit") { Console.WriteLine("Program is ending..."); break; }
                if (input.ToLower() == "help") { ShowHelp(); continue; }
                if (input.ToLower() == "cls" || input.ToLower() == "clear") { Console.Clear(); continue; }
                string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                parser.Execute(parts);
            }
        }


        private static void ShowHelp()
        {
            Console.WriteLine("\n=== Mini Calculator Commands ===");
            Console.WriteLine("add <num1> <num2>  : Addition");
            Console.WriteLine("sub <num1> <num2>  : Subtraction");
            Console.WriteLine("mul <num1> <num2>  : Multiplication");
            Console.WriteLine("div <num1> <num2>  : Division");
            Console.WriteLine("'cls' or 'clear'   : Clear console");
            Console.WriteLine("help               : Show this command list");
            Console.WriteLine("exit               : Exit the program\n");
        }
    }
}
