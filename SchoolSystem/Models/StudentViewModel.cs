using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Models
{
    public class StudentViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a user.")]
        public string? UserId { get; set; }

        [Required(ErrorMessage = "Please select a class.")]
        public int? ClassId { get; set; }

        public IFormFile? StudentPhoto { get; set; }

        public Guid StudentPhotoId { get; set; }
    }
}