using CalNotes.Helpers;
using System;

namespace CalNotes.Services
{
    internal class UniversityService
    {
        public void Calculate()
        {
            Console.Write("Midterm Score: ");
            if(!int.TryParse(Console.ReadLine(), out int midterm))
            {
                Console.WriteLine("Invalid Number!");
                return;
            }
            Console.Write("Final Score: ");
            if(!int.TryParse(Console.ReadLine(), out int finalExam))
            {
                Console.WriteLine("Invalid Number!");
                return;
            }

            double avarage = (midterm * 0.4) + (finalExam * 0.6);
            string letterGrade = GradeHelper.GetLetterGrade(avarage);

            Console.WriteLine($"Average: {avarage}");
            Console.WriteLine($"Letter Grade: {letterGrade}");
        }
    }
}
