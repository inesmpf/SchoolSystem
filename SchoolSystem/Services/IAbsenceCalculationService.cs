namespace SchoolSystem.Services
{
    public interface IAbsenceCalculationService
    {
        /// <summary>
        /// Calculates the absence percentage for a subject
        /// </summary>
        /// <param name="absenceHours">Total absence hours</param>
        /// <param name="totalHours">Total subject hours</param>
        /// <returns>Absence percentage</returns>
        decimal CalculateAbsencePercentage(int absenceHours, int totalHours);

        /// <summary>
        /// Determines whether a student is excluded due to absences
        /// </summary>
        /// <param name="absencePercentage">Student absence percentage</param>
        /// <param name="maximumAbsencePercentage">Maximum allowed absence percentage</param>
        /// <returns>True when the student is excluded</returns>
        bool IsExcluded(decimal absencePercentage, decimal maximumAbsencePercentage);
    }
}