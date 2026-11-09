using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository
    {
        private readonly DataContext _context;

        public SubjectRepository(DataContext context) : base(context)
        {
            _context = context;
        }


        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var subjects = _context.Subjects
                .AsNoTracking()
                .Where(s => s.Name == name);

            if (excludeId.HasValue)
            {
                subjects = subjects.Where(s => s.Id != excludeId.Value);
            }

            return await subjects.AnyAsync();
        }
    }
}