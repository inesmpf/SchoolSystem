using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        /// <summary>
        /// Gets all active students with their user and enrollments
        /// </summary>
        /// <returns>Active students with user and enrollments</returns>
        IQueryable<Student> GetAllActiveWithUserAndEnrollments();

        /// <summary>
        /// Gets a student by ID with their user and enrollments
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student with user and enrollments</returns>
        Task<Student?> GetByIdWithUserAndEnrollmentsAsync(int id);

        /// <summary>
        /// Gets a student by user ID
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>Student</returns>
        Task<Student?> GetByUserIdAsync(string userId);

        /// <summary>
        /// Gets all students actively enrolled in a class with their user information
        /// </summary>
        /// <param name="classId">Class ID</param>
        /// <returns>Actively enrolled students</returns>
        Task<List<Student>> GetByClassIdWithUserAsync(int classId);

        /// <summary>
        /// Deactivates a student and their active enrollment
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <returns>Async operation</returns>
        Task DeactivateStudentAsync(int studentId);

        /// <summary>
        /// Reactivates a student and enrolls them in the selected class
        /// </summary>
        /// <param name="studentId">Student ID</param>
        /// <param name="classId">Class ID</param>
        /// <returns>Async operation</returns>
        Task ReactivateStudentAsync(int studentId, int classId);

        /// <summary>
        /// Gets all inactive students with user and enrollment history
        /// </summary>
        /// <returns>Inactive students</returns>
        IQueryable<Student> GetAllInactiveWithUserAndEnrollments();
    }
}