using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class AlertEntryViewModel
    {
        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(500, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Message { get; set; } = string.Empty;
    }
}