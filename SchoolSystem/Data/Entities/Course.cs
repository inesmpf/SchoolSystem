using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Course : IEntity
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Name { get; set; }

        public ICollection<CourseSubject> CourseSubjects { get; set; } = new List<CourseSubject>();

        public ICollection<Class> Classes { get; set; } = new List<Class>();
    }
}
