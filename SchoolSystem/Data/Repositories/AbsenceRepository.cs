using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class AbsenceRepository : GenericRepository<Absence>, IAbsenceRepository
    {
        private readonly DataContext _context;

        public AbsenceRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Absence> GetAllWithDetails()
        {
            return _context.Absences
                .AsNoTracking()
                .Include(a => a.Student)
                    .ThenInclude(s => s.User)
                .Include(a => a.ClassSubject)
                    .ThenInclude(cs => cs.Subject)
                .Include(a => a.ClassSubject)
                    .ThenInclude(cs => cs.Class);
        }

        public async Task<Absence?> GetByIdWithDetailsAsync(int id)
        {
            return await GetAllWithDetails().FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}