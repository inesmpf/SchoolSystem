using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class StudentGradeItemViewModel
    {
        public decimal Value { get; set; }

        public Grade.AssessmentType Type { get; set; }

        public SchoolTerm Term { get; set; }

        public string? Description { get; set; }
    }
}