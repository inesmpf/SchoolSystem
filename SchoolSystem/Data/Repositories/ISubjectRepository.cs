using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ISubjectRepository : IGenericRepository<Subject>
    {
        /// <summary>
        /// Checks if a subject with the same name already exists
        /// </summary>
        /// <param name="name">Subject name</param>
        /// <param name="excludeId">Subject ID to exclude</param>
        /// <returns>True or false</returns>
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}