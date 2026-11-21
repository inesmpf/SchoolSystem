namespace SchoolSystem.Models
{
    public class ClassDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string CourseName { get; set; }

        public List<string> Subjects { get; set; } = new List<string>();
    }
}