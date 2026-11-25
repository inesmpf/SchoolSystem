using SchoolSystem.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class SchoolPeriodViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(9)]
        [RegularExpression(
            @"^\d{4}/\d{4}$",
            ErrorMessage = "The academic year must have the format YYYY/YYYY.")]
        [Display(Name = "Academic Year")]
        public string AcademicYear { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a school term.")]
        [Display(Name = "School Term")]
        public SchoolTerm? Term { get; set; }
    }
}