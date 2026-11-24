using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class GradeRepository : GenericRepository<Grade>, IGradeRepository
    {
        private readonly DataContext _context;

        public GradeRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public async Task CreateRangeAsync(IEnumerable<Grade> grades)
        {
            await _context.Grades.AddRangeAsync(grades);
            await _context.SaveChangesAsync();
        }

        public IQueryable<Grade> GetAllWithDetails()
        {
            return _context.Grades
                .AsNoTracking()
                .Include(g => g.Student)
                    .ThenInclude(s => s.User)
                .Include(g => g.ClassSubject)
                    .ThenInclude(cs => cs.Subject)
                .Include(g => g.ClassSubject)
                    .ThenInclude(cs => cs.Class);
        }

        public async Task<Grade?> GetByIdWithDetailsAsync(int id)
        {
            return await GetAllWithDetails()
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<bool> HasGradesByStudentIdAsync(int studentId)
        {
            return await _context.Grades
                .AsNoTracking()
                .AnyAsync(g => g.StudentId == studentId);
        }
    }
}