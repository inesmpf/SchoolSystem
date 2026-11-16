using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class CourseSubjectRepository : GenericRepository<CourseSubject>, ICourseSubjectRepository
    {
        private readonly DataContext _context;

        public CourseSubjectRepository(DataContext context) : base(context)
        {
            _context = context;
        }


        public async Task<CourseSubject?> GetByCourseAndSubjectAsync(int courseId, int subjectId)
        {
            return await _context.CourseSubjects.FirstOrDefaultAsync(cs => cs.CourseId == courseId && cs.SubjectId == subjectId);
        }


        public async Task<List<CourseSubject>> GetByCourseIdAsync(int courseId)
        {
            return await _context.CourseSubjects
                .Where(cs => cs.CourseId == courseId)
                .Include(cs => cs.Subject)
                .ToListAsync();
        }
    }
}
