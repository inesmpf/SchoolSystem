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
    }
}