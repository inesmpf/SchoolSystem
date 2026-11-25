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

        public async Task DeactivateStudentAsync(int studentId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == studentId);

                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                student.IsActive = false;

                var activeEnrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e =>
                        e.StudentId == studentId &&
                        e.IsActive);

                if (activeEnrollment != null)
                {
                    activeEnrollment.IsActive = false;
                }

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }

        public IQueryable<Student> GetAllActiveWithUserAndEnrollments()
        {
            return _context.Students
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Class)
                .Where(s => s.IsActive);
        }

        public IQueryable<Student> GetAllInactiveWithUserAndEnrollments()
        {
            return _context.Students
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Class)
                .Where(s => !s.IsActive);
        }

        public async Task<List<Student>> GetByClassIdWithUserAsync(int classId)
        {
            return await _context.Students
                .AsNoTracking()
                .Include(s => s.User)
                .Where(s =>
                    s.IsActive &&
                    s.Enrollments.Any(e =>
                        e.ClassId == classId &&
                        e.IsActive))
                .ToListAsync();
        }

        public async Task<Student?> GetByIdWithUserAndEnrollmentsAsync(int id)
        {
            return await _context.Students
                .AsNoTracking()
                .Include(s => s.User)
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Class)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student?> GetByUserIdAsync(string userId)
        {
            return await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task ReactivateStudentAsync(int studentId, int classId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == studentId);

                if (student == null)
                {
                    throw new InvalidOperationException("Student not found.");
                }

                var activeEnrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e =>
                        e.StudentId == studentId &&
                        e.IsActive);

                if (activeEnrollment != null)
                {
                    activeEnrollment.IsActive = false;
                }

                var existingEnrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e =>
                        e.StudentId == studentId &&
                        e.ClassId == classId);

                if (existingEnrollment != null)
                {
                    existingEnrollment.IsActive = true;
                }

                else
                {
                    var enrollment = new Enrollment
                    {
                        StudentId = studentId,
                        ClassId = classId,
                        IsActive = true
                    };

                    await _context.Enrollments.AddAsync(enrollment);
                }

                student.IsActive = true;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }
    }
}
