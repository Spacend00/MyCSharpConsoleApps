using FindNumberGame.Services;
using System;

namespace FindNumberGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MainLoop();
        }

        private static void MainLoop()
        {
            Menu();
            while (true) 
            {
                Console.Write(">>");
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) { Console.Clear(); Menu(); }
                if (input == "1") { GameLoop(); break; }
                if (input == "2") { Console.WriteLine("Program is ending..."); break; }
                else { Console.Clear(); Menu(); }
            }
        }

        private static void Menu()
        {
            Console.WriteLine("===Find Number Game===");
            Console.WriteLine("1. START");
            Console.WriteLine("2. EXIT");
        }

        private static void GameLoop()
        {
            GameService game = new GameService();
            Console.WriteLine("---GAME STARTED---");
            Console.WriteLine("Guess the number.");
            int rndNum = game.RandomNum();
            int health = 10;
            while (true) 
            {
                Console.WriteLine($"Health: {health}");
                Console.Write("Num: ");
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input)) { continue; }
                if (input == "q") { Console.Clear(); MainLoop(); break; }
                if (!int.TryParse(input, out int num)) continue;
                else
                {
                    health = game.CurrentHealth(health);
                    if (health <= 0) { Console.WriteLine("-Game Over-"); MainLoop(); break; }
                    string result = game.GameSer(input, rndNum);
                    if (result == "-You Win-") { Console.WriteLine(result); MainLoop(); break; }
                    Console.WriteLine(result);

                }
            }
        }

    }
}
