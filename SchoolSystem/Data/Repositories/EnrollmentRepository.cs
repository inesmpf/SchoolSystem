using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
    {
        private readonly DataContext _context;


        public EnrollmentRepository(DataContext context) : base(context)
        {
            _context = context;
        }


        public async Task<Enrollment?> GetActiveByStudentIdAsync(int studentId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Include(e => e.Class)
                .FirstOrDefaultAsync(e =>
                    e.StudentId == studentId &&
                    e.IsActive);
        }


        public async Task<List<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Include(e => e.Class)
                .Where(e => e.StudentId == studentId)
                .OrderByDescending(e => e.IsActive)
                .ThenByDescending(e => e.Class.AcademicYear)
                .ToListAsync();
        }


        public async Task<List<Enrollment>> GetActiveByClassIdWithStudentAsync(int classId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .Include(e => e.Student)
                    .ThenInclude(s => s.User)
                .Where(e =>
                    e.ClassId == classId &&
                    e.IsActive)
                .ToListAsync();
        }

        public async Task ChangeActiveEnrollmentAsync(int studentId, int classId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var currentEnrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e =>
                        e.StudentId == studentId &&
                        e.IsActive);

                if (currentEnrollment?.ClassId == classId)
                {
                    await transaction.CommitAsync();
                    return;
                }

                if (currentEnrollment != null)
                {
                    currentEnrollment.IsActive = false;

                    await _context.SaveChangesAsync();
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

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }

        public async Task<bool> HasEnrollmentsAsync(int studentId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .AnyAsync(e => e.StudentId == studentId);
        }

        public async Task<bool> HasEnrollmentsByClassIdAsync(int classId)
        {
            return await _context.Enrollments
                .AsNoTracking()
                .AnyAsync(e => e.ClassId == classId);
        }
    }
}