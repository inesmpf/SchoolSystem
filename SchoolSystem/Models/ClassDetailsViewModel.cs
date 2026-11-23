using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class ClassDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string AcademicYear { get; set; }

        public Class.ClassShift Shift { get; set; }

        public string CourseName { get; set; }

        public List<string> Subjects { get; set; } = new List<string>();
    }
}