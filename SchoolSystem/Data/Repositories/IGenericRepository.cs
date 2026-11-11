namespace SchoolSystem.Data.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>
        /// Gets all entities
        /// </summary>
        /// <returns>Entities</returns>
        IQueryable<T> GetAll();

        /// <summary>
        /// Gets an entity by its ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>Entity</returns>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Creates a new entity
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>Task</returns>
        Task CreateAsync(T entity);

        /// <summary>
        /// Updates an existing entity
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>Task</returns>
        Task UpdateAsync(T entity);

        /// <summary>
        /// Deletes an entity
        /// </summary>
        /// <param name="entity">Entity</param>
        /// <returns>Task</returns>
        Task DeleteAsync(T entity);

        /// <summary>
        /// Checks if an entity exists by its ID
        /// </summary>
        /// <param name="id">Entity ID</param>
        /// <returns>True or false</returns>
        Task<bool> ExistAsync(int id);
    }
}