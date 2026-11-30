using SchoolSystem.Mobile.Models;
using SchoolSystem.Mobile.Services;

namespace SchoolSystem.Mobile.Pages;

public partial class SubjectsPage : ContentPage
{
    private readonly ApiService _apiService;

    private List<Subject> _subjects = new();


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
            _subjects =
                await _apiService.GetSubjectsAsync();

            ApplyFilter();
        }
        catch (Exception)
        {
            await DisplayAlert(
                "Error",
                "Unable to load subjects.",
                "OK");
        }
        finally
        {
            SubjectsRefreshView.IsRefreshing = false;
        }
    }


    private void OnSearchTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        ApplyFilter();
    }


    private void ApplyFilter()
    {
        var searchText =
            SubjectSearchEntry.Text?
                .Trim()
                .ToLowerInvariant()
            ?? string.Empty;


        var filteredSubjects =
            string.IsNullOrWhiteSpace(searchText)

                ? _subjects

                : _subjects
                    .Where(subject =>
                        subject.Name
                            .ToLowerInvariant()
                            .Contains(searchText))
                    .ToList();


        SubjectsCollectionView.ItemsSource =
            filteredSubjects;


        SubjectCountLabel.Text =
            filteredSubjects.Count == 1
                ? "1 subject"
                : $"{filteredSubjects.Count} subjects";
    }


    private async void OnRefreshing( object sender, EventArgs e)
    {
        await LoadSubjectsAsync();
    }


    private async void OnAddClicked( object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreateSubjectPage));
    }


    private async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not Subject subject)
        {
            return;
        }


        SubjectsCollectionView.SelectedItem = null;


        await Shell.Current.GoToAsync(
            $"{nameof(SubjectDetailsPage)}?id={subject.Id}");
    }
}