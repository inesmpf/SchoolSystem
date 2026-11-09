using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ISubjectRepository : IGenericRepository<Subject>
    {
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    }
}