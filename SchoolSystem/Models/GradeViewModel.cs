using System.ComponentModel.DataAnnotations;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class GradeViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a student.")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "Please select a subject.")]
        public int? ClassSubjectId { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [Range(0, 20, ErrorMessage = "The grade must be between 0 and 20.")]
        public decimal? Value { get; set; }

        [Required(ErrorMessage = "Please select an assessment type.")]
        public Grade.AssessmentType? Type { get; set; }

        [Required(ErrorMessage = "Please select a school term.")]
        public Grade.SchoolTerm? Term { get; set; }

        [MaxLength(200, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string? Description { get; set; }

        public int StudentNumber { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;
    }
}