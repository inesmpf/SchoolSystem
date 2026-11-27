using SchoolSystem.Mobile.Pages;

namespace SchoolSystem.Mobile;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }


    private async void OnSubjectsClicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SubjectsPage));
    }
}