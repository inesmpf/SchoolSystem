namespace SchoolSystem.Models
{
    public class GradeSummaryViewModel
    {
        public int StudentId { get; set; }

        public int StudentNumber { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string AcademicYear { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;

        public List<GradePeriodAverageViewModel> PeriodAverages { get; set; } = new();

        public decimal FinalAverage { get; set; }

        public bool IsApproved { get; set; }
    }
}