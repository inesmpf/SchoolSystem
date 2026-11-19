using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class ClassViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please select a course.")]
        public int? CourseId { get; set; }
    }
}