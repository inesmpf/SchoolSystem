using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface IClassSubjectRepository : IGenericRepository<ClassSubject>
    {
        /// <summary>
        /// Gets the subjects assigned to a class
        /// </summary>
        /// <param name="classId">Class ID</param>
        /// <returns>Class subjects</returns>
        Task<List<ClassSubject>> GetByClassIdAsync(int classId);

        /// <summary>
        /// Checks if a class has assigned subjects
        /// </summary>
        /// <param name="classId">Class ID</param>
        /// <returns>True or false</returns>
        Task<bool> HasClassSubjectsAsync(int classId);
    }
}