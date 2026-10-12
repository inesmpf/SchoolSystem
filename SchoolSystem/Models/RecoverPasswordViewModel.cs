using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class RecoverPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
