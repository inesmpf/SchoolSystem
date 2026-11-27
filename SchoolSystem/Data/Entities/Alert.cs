using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Alert : IEntity
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(100, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The field {0} is required.")]
        [MaxLength(500, ErrorMessage = "The field {0} only can contain {1} characters length.")]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        [Required]
        public string CreatedByUserId { get; set; } = string.Empty;

        public User CreatedByUser { get; set; } = null!;

        public bool IsResolved { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }
}