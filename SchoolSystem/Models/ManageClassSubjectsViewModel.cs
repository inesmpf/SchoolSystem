namespace SchoolSystem.Models
{
    public class ManageClassSubjectsViewModel
    {
        public int ClassId { get; set; }

        public string Name { get; set; }

        public string CourseName { get; set; }

        public List<SubjectSelectionViewModel> Subjects { get; set; } = new List<SubjectSelectionViewModel>();
    }
}