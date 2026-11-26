using Microsoft.EntityFrameworkCore;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public class SchoolSettingRepository : GenericRepository<SchoolSetting>, ISchoolSettingRepository
    {
        private readonly DataContext _context;

        public SchoolSettingRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public async Task<SchoolSetting?> GetCurrentAsync()
        {
            return await _context.SchoolSettings
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }
    }
}