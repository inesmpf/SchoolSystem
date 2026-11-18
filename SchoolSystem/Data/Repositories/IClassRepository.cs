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
    }
}