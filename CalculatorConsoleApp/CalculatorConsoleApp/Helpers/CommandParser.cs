using CaltulatorConsoleApp.Services;
using System;
using System.Collections.Generic;

namespace CaltulatorConsoleApp.Helpers
{
    internal class CommandParser
    {
        private Calculator _calculator;
        private Dictionary<string, Func<int, int, int>> _commands;

        public CommandParser()
        {
            _calculator = new Calculator();
            _commands = new Dictionary<string, Func<int, int, int>>
            {
                ["add"] = _calculator.Add,
                ["sub"] = _calculator.Sub,
                ["mul"] = _calculator.Mul,
                ["div"] = _calculator.Div
            };
        }

        public void Execute(string[] inputParts)
        {
            if (inputParts.Length != 3)
            {
                Console.WriteLine("Invalid format! Use: <operation> <num1> <num2>");
                return;
            }

            string command = inputParts[0].ToLower();
            if (!_commands.ContainsKey(command))
            {
                Console.WriteLine("Unknown command! Type 'help' for available commands.");
                return;
            }

            int num1, num2;
            if (!int.TryParse(inputParts[1], out num1) || !int.TryParse(inputParts[2], out num2))
            {
                Console.WriteLine("Please enter valid numbers.");
                return;
            }

            try
            {
                int result = _commands[command](num1, num2);
                Console.WriteLine("Result: " + result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
