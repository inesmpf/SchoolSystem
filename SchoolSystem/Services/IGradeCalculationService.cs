using SchoolSystem.Data.Entities;

namespace SchoolSystem.Services
{
    public interface IGradeCalculationService
    {
        /// <summary>
        /// Calculates the average grade for a school period
        /// </summary>
        /// <param name="grades">Grades to calculate</param>
        /// <returns>Period average or null when there are no grades</returns>
        decimal? CalculatePeriodAverage(IEnumerable<Grade> grades);

        /// <summary>
        /// Calculates the final average for a subject
        /// </summary>
        /// <param name="grades">All grades for the subject</param>
        /// <returns>Final average or null when there are no grades</returns>
        decimal? CalculateFinalAverage(IEnumerable<Grade> grades);
    }
}