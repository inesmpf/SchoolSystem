using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        /// <summary>
        /// Gets all students with their user and class
        /// </summary>
        /// <returns>Students with user and class</returns>
        IQueryable<Student> GetAllWithUserAndClass();

        /// <summary>
        /// Gets a student with their user and class
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <returns>Student with user and class</returns>
        Task<Student?> GetByIdWithUserAndClassAsync(int id);

        /// <summary>
        /// Gets a student by user ID
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>Student</returns>
        Task<Student?> GetByUserIdAsync(string userId);

        /// <summary>
        /// Gets all students from a class with their user information
        /// </summary>
        /// <param name="classId">Class ID</param>
        /// <returns>Students</returns>
        Task<List<Student>> GetByClassIdWithUserAsync(int classId);
    }
}