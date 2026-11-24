using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        private readonly DataContext _context;

        public StudentRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Student> GetAllWithUserAndClass()
        {
            return _context.Students
               .AsNoTracking()
               .Include(s => s.User)
               .Include(s => s.Class);
        }

        public async Task<List<Student>> GetByClassIdWithUserAsync(int classId)
        {
            return await _context.Students
                .AsNoTracking()
                .Include(s => s.User)
                .Where(s => s.ClassId == classId)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdWithUserAndClassAsync(int id)
        {
            return await _context.Students
               .AsNoTracking()
               .Include(s => s.User)
               .Include(s => s.Class)
               .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student?> GetByUserIdAsync(string userId)
        {
            return await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }
    }
}
