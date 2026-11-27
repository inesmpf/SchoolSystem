using SchoolSystem.Mobile.Models;
using SchoolSystem.Mobile.Services;

namespace SchoolSystem.Mobile.Pages;

[QueryProperty(nameof(SubjectId), "id")]
public partial class EditSubjectPage : ContentPage
{
    private readonly ApiService _apiService;

    private int _subjectId;


    public string SubjectId
    {
        set
        {
            int.TryParse(value, out _subjectId);
        }
    }


    public EditSubjectPage()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadSubjectAsync();
    }


    private async Task LoadSubjectAsync()
    {
        try
        {
            var subject = await _apiService.GetSubjectAsync(_subjectId);

            if (subject == null)
            {
                return;
            }

            NameEntry.Text = subject.Name;
            WeeklyHoursEntry.Text = subject.WeeklyHours.ToString();

            TotalHoursEntry.Text = subject.TotalHours.ToString();
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "Unable to load the subject.", "OK");
        }
    }


    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!ValidateData())
        {
            return;
        }

        var subject = new Subject
        {
            Id = _subjectId,
            Name = NameEntry.Text.Trim(),
            WeeklyHours = int.Parse(WeeklyHoursEntry.Text),
            TotalHours = int.Parse(TotalHoursEntry.Text)
        };

        try
        {
            await _apiService.UpdateSubjectAsync(subject);

            await DisplayAlert("Success", "Subject updated successfully.", "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "The subject could not be updated.", "OK");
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

        if (!int.TryParse(WeeklyHoursEntry.Text, out var weeklyHours) || weeklyHours <= 0)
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