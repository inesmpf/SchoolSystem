using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class ReactivateStudentViewModel
    {
        public int Id { get; set; }

        public int StudentNumber { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a class.")]
        [Display(Name = "Class")]
        public int? ClassId { get; set; }

        public List<SelectListItem> Classes { get; set; } = new();
    }
}