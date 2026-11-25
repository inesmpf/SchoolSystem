using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using SchoolSystem.Data.Entities;

namespace SchoolSystem.Models
{
    public class GradeEntryViewModel
    {
        [Required(ErrorMessage = "Please select a class.")]
        public int? ClassId { get; set; }

        [Required(ErrorMessage = "Please select a subject.")]
        public int? ClassSubjectId { get; set; }

        [Required(ErrorMessage = "Please select an assessment type.")]
        public Grade.AssessmentType? Type { get; set; }

        [Required(ErrorMessage = "The school period is required.")]
        [Display(Name = "School Period")]
        public int? SchoolPeriodId { get; set; }

        [MaxLength(200, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string? Description { get; set; }

        public List<StudentGradeViewModel> Students { get; set; } = new List<StudentGradeViewModel>();

        public List<SelectListItem> Classes { get; set; } = new List<SelectListItem>();

        public List<SelectListItem> Subjects { get; set; } = new List<SelectListItem>();

        public List<SelectListItem> SchoolPeriods { get; set; } = new();
    }
}