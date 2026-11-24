namespace SchoolSystem.Data.Entities
{
    public class Enrollment : IEntity
    {
        public int Id { get; set; }

        public int StudentId { get; set; }

        public Student Student { get; set; } = null!;

        public int ClassId { get; set; }

        public Class Class { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}