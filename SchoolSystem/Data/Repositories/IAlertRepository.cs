using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IAlertRepository : IGenericRepository<Alert>
    {
        /// <summary>
        /// Gets all alerts with their creator
        /// </summary>
        /// <returns>Alerts with creator information</returns>
        IQueryable<Alert> GetAllWithUser();

        /// <summary>
        /// Gets an alert by ID with its creator
        /// </summary>
        /// <param name="id">Alert ID</param>
        /// <returns>Alert with creator information</returns>
        Task<Alert?> GetByIdWithUserAsync(int id);
    }
}