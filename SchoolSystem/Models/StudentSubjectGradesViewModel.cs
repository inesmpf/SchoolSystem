namespace SchoolSystem.Models
{
    public class StudentSubjectGradesViewModel
    {
        public string ClassName { get; set; } = string.Empty;

        public string AcademicYear { get; set; } = string.Empty;

        public string SubjectName { get; set; } = string.Empty;

        public List<StudentGradeItemViewModel> Grades { get; set; } = new();

        public List<GradePeriodAverageViewModel> PeriodAverages { get; set; } = new();

        public decimal FinalAverage { get; set; }

        public bool IsApproved { get; set; }
    }
}