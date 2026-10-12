using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class SetPasswordViewModel
    {
        [Required]
        public string UserName { get; set; }


        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The passwords do not match.")]
        public string ConfirmPassword { get; set; }


        [Required]
        public string Token { get; set; }
    }
}
