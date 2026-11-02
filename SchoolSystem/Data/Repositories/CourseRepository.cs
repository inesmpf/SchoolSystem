using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        private readonly DataContext _context;

        public CourseRepository(DataContext context) : base(context)
        {
            _context = context;
        }


        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var courses = _context.Courses
                .AsNoTracking()
                .Where(c => c.Name == name);

            if (excludeId.HasValue)
            {
                courses = courses.Where(c => c.Id != excludeId.Value);
            }

            return await courses.AnyAsync();
        }
    }
}