using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        /// <summary>
        /// Checks if a course with the same name already exists
        /// </summary>
        /// <param name="name">Course name</param>
        /// <param name="excludeId">Course ID to exclude</param>
        /// <returns>True or false</returns>
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}