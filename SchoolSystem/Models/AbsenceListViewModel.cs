namespace SchoolSystem.Models
{
    public class AbsenceListViewModel
    {
        public int Id { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int Hours { get; set; }
    }
}