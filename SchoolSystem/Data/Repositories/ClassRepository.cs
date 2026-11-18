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


        public IQueryable<Class> GetAllWithCourse()
        {
            return _context.Classes
                .AsNoTracking()
                .Include(c => c.Course);
        }
    }
}