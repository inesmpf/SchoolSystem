using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ISchoolPeriodRepository : IGenericRepository<SchoolPeriod>
    {
        /// <summary>
        /// Gets school periods by academic year
        /// </summary>
        /// <param name="academicYear">Academic year</param>
        /// <returns>School periods</returns>
        Task<List<SchoolPeriod>> GetByAcademicYearAsync(string academicYear);

        /// <summary>
        /// Gets a school period by academic year and term
        /// </summary>
        /// <param name="academicYear">Academic year</param>
        /// <param name="term">School term</param>
        /// <returns>School period</returns>
        Task<SchoolPeriod?> GetByAcademicYearAndTermAsync(string academicYear, SchoolTerm term);

        /// <summary>
        /// Checks if a school period already exists
        /// </summary>
        /// <param name="academicYear">Academic year</param>
        /// <param name="term">School term</param>
        /// <param name="excludeId">School period ID to exclude</param>
        /// <returns>True or false</returns>
        Task<bool> ExistsAsync(string academicYear, SchoolTerm term, int? excludeId = null);

        /// <summary>
        /// Checks if a school period has grades
        /// </summary>
        /// <param name="schoolPeriodId">School period ID</param>
        /// <returns>True or false</returns>
        Task<bool> HasGradesAsync(int schoolPeriodId);
    }
}