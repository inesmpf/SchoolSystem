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

        public ICollection<ClassSubject> ClassSubjects { get; set; } = new List<ClassSubject>();

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}