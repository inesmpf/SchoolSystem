using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ISchoolSettingRepository : IGenericRepository<SchoolSetting>
    {
        /// <summary>
        /// Gets the current school settings
        /// </summary>
        /// <returns>School settings or null when not configured</returns>
        Task<SchoolSetting?> GetCurrentAsync();
    }
}