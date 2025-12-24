using System;

namespace CalNotes.Services
{
    internal class HighSchoolService
    {
        public void Calculate()
        {
            Console.Write("First Exam: ");
            if(!int.TryParse(Console.ReadLine(), out int firstExam))
            {
                Console.WriteLine("Invalid Number!");
                return;
            }
            Console.Write("Second Exam: ");
            if (!int.TryParse(Console.ReadLine(), out int secondExam))
            {
                Console.WriteLine("Invalid Number!");
                return;
            }

            double average = (firstExam + secondExam) / 2.0;
            Console.WriteLine($"Average: {average}");
        }
    }
}
