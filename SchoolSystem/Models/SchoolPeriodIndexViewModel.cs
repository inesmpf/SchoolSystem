using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class SchoolPeriodIndexViewModel
    {
        public int Id { get; set; }

        public string AcademicYear { get; set; } = string.Empty;

        public SchoolTerm Term { get; set; }

        public bool IsClosed { get; set; }

        public bool HasGrades { get; set; }
    }
}