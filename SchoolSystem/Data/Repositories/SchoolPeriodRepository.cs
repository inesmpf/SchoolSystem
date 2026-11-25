using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class SchoolPeriodRepository : GenericRepository<SchoolPeriod>, ISchoolPeriodRepository
    {
        private readonly DataContext _context;


        public SchoolPeriodRepository(DataContext context) : base(context)
        {
            _context = context;
        }


        public async Task<List<SchoolPeriod>> GetByAcademicYearAsync(string academicYear)
        {
            return await _context.SchoolPeriods
                .AsNoTracking()
                .Where(sp => sp.AcademicYear == academicYear)
                .OrderBy(sp => sp.Term)
                .ToListAsync();
        }


        public async Task<SchoolPeriod?> GetByAcademicYearAndTermAsync(string academicYear, SchoolTerm term)
        {
            return await _context.SchoolPeriods
                .AsNoTracking()
                .FirstOrDefaultAsync(sp =>
                    sp.AcademicYear == academicYear &&
                    sp.Term == term);
        }


        public async Task<bool> ExistsAsync(string academicYear, SchoolTerm term, int? excludeId = null)
        {
            var schoolPeriods = _context.SchoolPeriods
                .AsNoTracking()
                .Where(sp =>
                    sp.AcademicYear == academicYear &&
                    sp.Term == term);

            if (excludeId.HasValue)
            {
                schoolPeriods = schoolPeriods.Where(sp => sp.Id != excludeId.Value);
            }

            return await schoolPeriods.AnyAsync();
        }

        public async Task<bool> HasGradesAsync(int schoolPeriodId)
        {
            return await _context.Grades
                .AsNoTracking()
                .AnyAsync(g => g.SchoolPeriodId == schoolPeriodId);
        }
    }
}