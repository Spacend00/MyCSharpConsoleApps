
namespace CalNotes.Helpers
{
    internal class GradeHelper
    {
        public static string GetLetterGrade(double score)
        {
            if (score >= 90 && score <= 100)
                return "AA";
            else if (score >= 85)
                return "BA";
            else if (score >= 80)
                return "BB";
            else if (score >= 75)
                return "CB";
            else if (score >= 70)
                return "CC";
            else if (score >= 65)
                return "DC";
            else if (score >= 60)
                return "DD";
            else if (score >= 50)
                return "FD";
            else
                return "FF";
        }
    }
}
