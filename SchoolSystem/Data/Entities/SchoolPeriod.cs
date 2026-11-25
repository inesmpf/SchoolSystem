using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class SchoolPeriod : IEntity
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(9)]
        [RegularExpression(
            @"^\d{4}/\d{4}$",
            ErrorMessage = "The academic year must have the format YYYY/YYYY.")]
        public string AcademicYear { get; set; } = null!;

        public SchoolTerm Term { get; set; }

        public bool IsClosed { get; set; }

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}