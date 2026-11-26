namespace SchoolSystem.Services
{
    public class AbsenceCalculationService : IAbsenceCalculationService
    {
        public decimal CalculateAbsencePercentage(int absenceHours, int totalHours)
        {
            if (absenceHours < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(absenceHours), "Absence hours cannot be negative.");
            }

            if (totalHours <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalHours), "Total hours must be greater than zero.");
            }

            var percentage = (decimal)absenceHours / totalHours * 100;

            return Math.Round(percentage, 2);
        }

        public bool IsExcluded(decimal absencePercentage, decimal maximumAbsencePercentage)
        {
            return absencePercentage >= maximumAbsencePercentage;
        }
    }
}