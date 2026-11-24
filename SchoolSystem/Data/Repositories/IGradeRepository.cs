using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IGradeRepository : IGenericRepository<Grade>
    {
        /// <summary>
        /// Gets all grades with related data
        /// </summary>
        /// <returns>Grades</returns>
        IQueryable<Grade> GetAllWithDetails();

        /// <summary>
        /// Gets a grade by ID with related data
        /// </summary>
        /// <param name="id">Grade ID</param>
        /// <returns>Grade</returns>
        Task<Grade?> GetByIdWithDetailsAsync(int id);

        /// <summary>
        /// Creates multiple grades
        /// </summary>
        /// <param name="grades">Grades to create</param>
        /// <returns>Async operation</returns>
        Task CreateRangeAsync(IEnumerable<Grade> grades);

        /// <summary>
        /// Checks if a student has grades
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <returns>True or false</returns>
        Task<bool> HasGradesByStudentIdAsync(int studentId);
    }
}