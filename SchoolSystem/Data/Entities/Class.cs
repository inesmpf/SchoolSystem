using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Class : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Name { get; set; }

        public int CourseId { get; set; }

        public Course Course { get; set; } = null!;

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(9, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        [RegularExpression(@"^\d{4}/\d{4}$", ErrorMessage = "The academic year must have the format YYYY/YYYY.")]
        public string AcademicYear { get; set; }

        public enum ClassShift
        {
            Day = 1,
            Night = 2
        }

        public ClassShift Shift { get; set; }

        public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}