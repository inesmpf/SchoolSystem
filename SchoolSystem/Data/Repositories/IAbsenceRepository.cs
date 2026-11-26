using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IAbsenceRepository : IGenericRepository<Absence>
    {
        /// <summary>
        /// Gets all absences with student, class and subject details
        /// </summary>
        /// <returns>Absences with related details</returns>
        IQueryable<Absence> GetAllWithDetails();

        /// <summary>
        /// Gets an absence by ID with student, class and subject details
        /// </summary>
        /// <param name="id">Absence ID</param>
        /// <returns>Absence with related details</returns>
        Task<Absence?> GetByIdWithDetailsAsync(int id);
    }
}