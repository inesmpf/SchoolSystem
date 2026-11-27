using SchoolSystem.Mobile.Models;
using SchoolSystem.Mobile.Services;
using System.Xml;

namespace SchoolSystem.Mobile.Pages;

[QueryProperty(nameof(SubjectId), "id")]
public partial class SubjectDetailsPage : ContentPage
{
    private readonly ApiService _apiService;

    private Subject? _subject;

    private int _subjectId;


    public string SubjectId
    {
        set
        {
            int.TryParse(value, out _subjectId);
        }
    }


    public SubjectDetailsPage()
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
            _subject = await _apiService.GetSubjectAsync(_subjectId);

            if (_subject == null)
            {
                return;
            }

            NameLabel.Text = _subject.Name;
            WeeklyHoursLabel.Text = $"{_subject.WeeklyHours} hours";

            TotalHoursLabel.Text = $"{_subject.TotalHours} hours";
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "Unable to load the subject.", "OK");
        }
    }


    private async void OnEditClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(EditSubjectPage)}?id={_subjectId}");
    }


    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var answer = await DisplayAlert("Delete Subject", "Are you sure you want to delete this subject?", "Delete", "Cancel");

        if (!answer)
        {
            return;
        }

        try
        {
            await _apiService.DeleteSubjectAsync(_subjectId);

            await DisplayAlert("Success", "Subject deleted successfully.", "OK");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "The subject could not be deleted.", "OK");
        }
    }
}