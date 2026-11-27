using SchoolSystem.Mobile.Pages;

namespace SchoolSystem.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(SubjectsPage),
            typeof(SubjectsPage));

        Routing.RegisterRoute(
            nameof(SubjectDetailsPage),
            typeof(SubjectDetailsPage));

        Routing.RegisterRoute(
            nameof(CreateSubjectPage),
            typeof(CreateSubjectPage));

        Routing.RegisterRoute(
            nameof(EditSubjectPage),
            typeof(EditSubjectPage));
    }
}