namespace SchoolSystem.Data.Entities
{
    public class ClassSubject : IEntity
    {
        public int Id { get; set; }

        public int ClassId { get; set; }

        public Class Class { get; set; } = null!;

        public int SubjectId { get; set; }

        public Subject Subject { get; set; } = null!;

        public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    }
}