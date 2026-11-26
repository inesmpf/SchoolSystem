using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Subject : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Name { get; set; }

        [Display(Name = "Weekly Hours")]
        [Range(1, int.MaxValue, ErrorMessage = "The field {0} must be greater than 0.")]
        public int WeeklyHours { get; set; }

        [Display(Name = "Total Hours")]
        [Range(1, int.MaxValue, ErrorMessage = "The field {0} must be greater than 0.")]
        public int TotalHours { get; set; }

        public ICollection<CourseSubject> CourseSubjects { get; set; } = new List<CourseSubject>();

        public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();
    }
}
