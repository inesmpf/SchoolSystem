using SchoolSystem.Mobile.Pages;
using SchoolSystem.Mobile.Services;

namespace SchoolSystem.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService;

    private bool _hasAnimated;


    public MainPage()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadOverviewAsync();

        if (!_hasAnimated)
        {
            _hasAnimated = true;

            LogoImage.Opacity = 0;
            LogoImage.Scale = 0.85;

            await Task.WhenAll(
                LogoImage.FadeTo(1, 400),
                LogoImage.ScaleTo(1, 400)
            );
        }
    }


    private async Task LoadOverviewAsync()
    {
        try
        {
            var subjects =
                await _apiService.GetSubjectsAsync();

            SubjectCountLabel.Text =
                subjects.Count.ToString();
        }
        catch (Exception)
        {
            SubjectCountLabel.Text = "—";
        }
    }


    private async void OnSubjectsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(SubjectsPage));
    }
}