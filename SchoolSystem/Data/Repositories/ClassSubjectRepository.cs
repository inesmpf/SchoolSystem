using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class ClassSubjectRepository : GenericRepository<ClassSubject>, IClassSubjectRepository
    {
        private readonly DataContext _context;

        public ClassSubjectRepository(DataContext context) : base(context)
        {
            _context = context;
        }


        public async Task<List<ClassSubject>> GetByClassIdAsync(int classId)
        {
            return await _context.ClassSubjects
                .Where(cs => cs.ClassId == classId)
                .Include(cs => cs.Subject)
                .ToListAsync();
        }

        public async Task<bool> HasClassSubjectsAsync(int classId)
        {
            return await _context.ClassSubjects
                .AsNoTracking()
                .AnyAsync(cs => cs.ClassId == classId);
        }
    }
}