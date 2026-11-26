namespace SchoolSystem.Models
{
    public class AbsenceSummaryViewModel
    {
        public int StudentId { get; set; }

        public string StudentName { get; set; } = string.Empty;

        public string ClassName { get; set; } = string.Empty;

        public string AcademicYear { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;

        public int TotalHours { get; set; }

        public int AbsenceHours { get; set; }

        public decimal AbsencePercentage { get; set; }

        public decimal? MaximumAbsencePercentage { get; set; }

        public bool? IsExcluded { get; set; }

        public List<AbsenceItemViewModel> Absences { get; set; } = new();
    }
}