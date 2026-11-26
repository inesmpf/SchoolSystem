using SchoolSystem.Data.Entities;

namespace SchoolSystem.Services
{
    public class GradeCalculationService : IGradeCalculationService
    {
        public decimal? CalculatePeriodAverage(IEnumerable<Grade> grades)
        {
            var gradeList = grades.ToList();

            if (!gradeList.Any())
            {
                return null;
            }

            var average = gradeList.Average(g => g.Value);

            return Math.Round(average, 2);
        }

        public decimal? CalculateFinalAverage(IEnumerable<Grade> grades)
        {
            var gradeList = grades.ToList();

            if (!gradeList.Any())
            {
                return null;
            }

            var average = gradeList.Average(g => g.Value);

            return Math.Round(average, 2);
        }
    }
}