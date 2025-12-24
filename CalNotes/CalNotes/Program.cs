using CalNotes.Services;
using System;

namespace CalNotes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunConsole();
        }

        private static void RunConsole()
        {
            HighSchoolService highSchoolService = new HighSchoolService();
            UniversityService universityService = new UniversityService();

            bool running = true;
            while (running) 
            {
                Console.Write("/C>");
                string input = Console.ReadLine()?.Trim().ToLower();

                switch (input)
                {
                    case "highsc":
                        highSchoolService.Calculate();
                        break;
                    case "uni":
                        universityService.Calculate(); 
                        break;
                    case "exit":
                        running = false;
                        break;
                    case "help":
                        ShowHelp();
                        break;
                    case "":
                        continue;
                    default:
                        Console.WriteLine("Please enter a valid command! (type 'help' for a list)");
                        break;
                }
            }
        }

        private static void ShowHelp()
        {
            Console.WriteLine("\n=== CalNotes Command List ===");
            Console.WriteLine("highsc   : Calculate high school average (2 exams)");
            Console.WriteLine("uni      : Calculate university average (midterm + final)");
            Console.WriteLine("help     : Show this command list");
            Console.WriteLine("exit     : Exit the program\n");
        }
    }
}
