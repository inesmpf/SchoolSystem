using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Data.Entities
{
    public class Grade : IEntity
    {
        public enum AssessmentType
        {
            Test = 1,
            Assignment = 2,
            Exam = 3
        }

        public enum SchoolTerm
        {
            [Display(Name = "First Term")]
            FirstTerm = 1,

            [Display(Name = "Second Term")]
            SecondTerm = 2,

            [Display(Name = "Third Term")]
            ThirdTerm = 3
        }

        public int Id { get; set; }

        [Range(0, 20)]
        public decimal Value { get; set; }

        public AssessmentType Type { get; set; }

        public SchoolTerm Term { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        public int ClassSubjectId { get; set; }

        public ClassSubject ClassSubject { get; set; } = null!;

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}