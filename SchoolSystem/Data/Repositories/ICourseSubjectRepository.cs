using SchoolSystem.Data.Entities;

namespace SchoolSystem.Data.Repositories
{
    public interface ICourseSubjectRepository : IGenericRepository<CourseSubject>
    {
        /// <summary>
        /// Gets the subjects assigned to a course
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <returns>Course subjects</returns>
        Task<List<CourseSubject>> GetByCourseIdAsync(int courseId);

        /// <summary>
        /// Gets a course subject association
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <param name="subjectId">Subject ID</param>
        /// <returns>Course subject</returns>
        Task<CourseSubject?> GetByCourseAndSubjectAsync(int courseId, int subjectId);
    }
}