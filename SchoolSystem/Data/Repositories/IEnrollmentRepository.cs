using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IEnrollmentRepository : IGenericRepository<Enrollment>
    {
        /// <summary>
        /// Gets the active enrollment for a student
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <returns>Active enrollment</returns>
        Task<Enrollment?> GetActiveByStudentIdAsync(int studentId);


        /// <summary>
        /// Gets all enrollments for a student
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <returns>Student enrollments</returns>
        Task<List<Enrollment>> GetByStudentIdAsync(int studentId);


        /// <summary>
        /// Gets all active enrollments for a class with student information
        /// </summary>
        /// <param name="classId">Class ID</param>
        /// <returns>Active class enrollments</returns>
        Task<List<Enrollment>> GetActiveByClassIdWithStudentAsync(int classId);


        /// <summary>
        /// Changes the active enrollment of a student
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <param name="classId">New class ID</param>
        /// <returns>Async operation</returns>
        Task ChangeActiveEnrollmentAsync(int studentId, int classId);

        /// <summary>
        /// Checks if a student has enrollments
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <returns>True or false</returns>
        Task<bool> HasEnrollmentsAsync(int studentId);

        /// <summary>
        /// Checks if a class has enrollments
        /// </summary>
        /// <param name="classId">Class ID</param>
        /// <returns>True or false</returns>
        Task<bool> HasEnrollmentsByClassIdAsync(int classId);
    }
}