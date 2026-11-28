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

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        LogoImage.Opacity = 0;
        LogoImage.Scale = 0.8;

        await Task.WhenAll(
            LogoImage.FadeTo(1, 500),
            LogoImage.ScaleTo(1, 500)
        );
    }
}