using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select an e-mail.")]
        public string? UserId { get; set; }

        public string? Email { get; set; }

        [Required(ErrorMessage = "Please select a class.")]
        public int? ClassId { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(200, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Address { get; set; }

        public IFormFile? StudentPhoto { get; set; }

        public Guid StudentPhotoId { get; set; }
    }
}