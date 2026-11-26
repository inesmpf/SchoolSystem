using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class AbsenceEntryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [Display(Name = "Class")]
        public int? ClassId { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [Display(Name = "Subject")]
        public int? ClassSubjectId { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [Display(Name = "Student")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "The field {0} must be greater than 0.")]
        public int? Hours { get; set; }

        public List<SelectListItem> Classes { get; set; } = new();

        public List<SelectListItem> Subjects { get; set; } = new();

        public List<SelectListItem> Students { get; set; } = new();
    }
}