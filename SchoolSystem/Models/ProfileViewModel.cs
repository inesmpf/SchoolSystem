using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SchoolSystem.Models
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [ValidateNever]
        [Display(Name = "E-mail")]
        public string Email { get; set; }

        [MaxLength(20, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [ValidateNever]
        public string Role { get; set; }

        [ValidateNever]
        public string? ImageFullPath { get; set; }

        [Display(Name = "Profile Photo")]
        public IFormFile? ImageFile { get; set; }
    }
}