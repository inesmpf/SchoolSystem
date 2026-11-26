using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class MyCourseViewModel
    {
        public string CourseName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string AcademicYear { get; set; } = string.Empty;

        public Class.ClassShift Shift { get; set; }

        public int TotalWeeklyHours { get; set; }

        public List<Subject> Subjects { get; set; } = new();
    }
}