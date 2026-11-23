using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IClassRepository : IGenericRepository<Class>
    {
        /// <summary>
        /// Gets all classes with their course
        /// </summary>
        /// <returns>Classes with course</returns>
        IQueryable<Class> GetAllWithCourse();


        /// <summary>
        /// Gets a class with its course
        /// </summary>
        /// <param name="id">Class ID</param>
        /// <returns>Class with course</returns>
        Task<Class?> GetByIdWithCourseAsync(int id);

        /// <summary>
        /// Checks if a class with the same name exists
        /// </summary>
        /// <param name="name">Class name</param>
        /// <param name="excludeId">Class ID to exclude</param>
        /// <returns>True or false</returns>
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);

    }
}