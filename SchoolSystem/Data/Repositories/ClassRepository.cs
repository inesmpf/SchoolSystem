using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class ClassRepository : GenericRepository<Class>, IClassRepository
    {
        private readonly DataContext _context;

        public ClassRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            return await _context.Classes.AnyAsync(c => c.Name == name && (!excludeId.HasValue || c.Id != excludeId.Value));

        }

        public IQueryable<Class> GetAllWithCourse()
        {
            return _context.Classes
                .AsNoTracking()
                .Include(c => c.Course);
        }

        public async Task<Class?> GetByIdWithCourseAsync(int id)
        {
            return await _context.Classes
                .AsNoTracking()
                .Include(c => c.Course)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}