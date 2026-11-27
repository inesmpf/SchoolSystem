using SchoolSystem.Mobile.Models;
using SchoolSystem.Mobile.Services;

namespace SchoolSystem.Mobile.Pages;

public partial class SubjectsPage : ContentPage
{
    private readonly ApiService _apiService;


    public SubjectsPage()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadSubjectsAsync();
    }


    private async Task LoadSubjectsAsync()
    {
        try
        {
            SubjectsCollectionView.ItemsSource = await _apiService.GetSubjectsAsync();
        }
        catch (Exception)
        {
            await DisplayAlert("Error", "Unable to load subjects.", "OK");
        }
        finally
        {
            SubjectsRefreshView.IsRefreshing = false;
        }
    }


    private async void OnRefreshing(object sender, EventArgs e)
    {
        await LoadSubjectsAsync();
    }


    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreateSubjectPage));
    }


    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Subject subject)
        {
            return;
        }

        SubjectsCollectionView.SelectedItem = null;

        await Shell.Current.GoToAsync($"{nameof(SubjectDetailsPage)}?id={subject.Id}");
    }
}