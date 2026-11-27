using SchoolSystem.Mobile.Models;
using SchoolSystem.Mobile.Services;

namespace SchoolSystem.Mobile.Pages;

public partial class CreateSubjectPage : ContentPage
{
    private readonly ApiService _apiService;


    public CreateSubjectPage()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }


    private async void OnCreateClicked(object sender, EventArgs e)
    {
        if (!ValidateData())
        {
            return;
        }

        var subject = new Subject
        {
            Name = NameEntry.Text.Trim(),
            WeeklyHours = int.Parse(WeeklyHoursEntry.Text),
            TotalHours = int.Parse(TotalHoursEntry.Text)
        };

        try
        {
            await _apiService.CreateSubjectAsync(subject);

            await DisplayAlert("Success", "Subject created successfully.", "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "The subject could not be created.", "OK");
        }
    }


    private bool ValidateData()
    {
        ValidationLabel.IsVisible = true;

        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            ValidationLabel.Text = "The subject name is required.";

            return false;
        }

        if (!int.TryParse(
            WeeklyHoursEntry.Text, out var weeklyHours) || weeklyHours <= 0)
        {
            ValidationLabel.Text = "Weekly hours must be greater than 0.";

            return false;
        }

        if (!int.TryParse(TotalHoursEntry.Text, out var totalHours) || totalHours <= 0)
        {
            ValidationLabel.Text = "Total hours must be greater than 0.";

            return false;
        }

        ValidationLabel.IsVisible = false;

        return true;
    }
}