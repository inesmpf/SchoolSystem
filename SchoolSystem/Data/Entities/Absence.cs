using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Absence : IEntity
    {
        public int Id { get; set; }

        public DateTime Date { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "The field {0} must be greater than 0.")]
        public int Hours { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        public int ClassSubjectId { get; set; }

        public ClassSubject ClassSubject { get; set; } = null!;
    }
}