using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class AlertRepository : GenericRepository<Alert>, IAlertRepository
    {
        private readonly DataContext _context;

        public AlertRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Alert> GetAllWithUser()
        {
            return _context.Alerts
                .AsNoTracking()
                .Include(a => a.CreatedByUser);
        }

        public async Task<Alert?> GetByIdWithUserAsync(int id)
        {
            return await GetAllWithUser()
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}