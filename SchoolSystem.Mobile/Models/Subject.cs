namespace SchoolSystem.Mobile.Models
{
    public class Subject
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int WeeklyHours { get; set; }

        public int TotalHours { get; set; }
    }
}