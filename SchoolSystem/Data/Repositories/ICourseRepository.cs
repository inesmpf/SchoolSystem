using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}