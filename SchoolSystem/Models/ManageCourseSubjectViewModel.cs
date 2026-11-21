namespace SchoolSystem.Models
{
    public class ManageCourseSubjectsViewModel
    {
        public int CourseId { get; set; }

        public string Name { get; set; }

        public List<SubjectSelectionViewModel> Subjects { get; set; } = new List<SubjectSelectionViewModel>();
    }


    public class SubjectSelectionViewModel
    {
        public int SubjectId { get; set; }

        public string Name { get; set; }

        public bool IsSelected { get; set; }
    }
}