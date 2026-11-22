using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Student : IEntity
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public User User { get; set; } = null!;

        public int ClassId { get; set; }

        public Class Class { get; set; } = null!;

        public Guid StudentPhotoId { get; set; }
    }
}