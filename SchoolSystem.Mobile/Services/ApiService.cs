using System.Net.Http.Json;
using SchoolSystem.Mobile.Models;

namespace SchoolSystem.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;


        public ApiService()
        {
            var handler = new HttpClientHandler();

#if DEBUG
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
#endif

#if ANDROID
            var baseUrl = "https://10.0.2.2:7061/api/";
#else
            var baseUrl = "https://localhost:7061/api/";
#endif

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl)
            };
        }


        public async Task<List<Subject>> GetSubjectsAsync()
        {
            var subjects = await _httpClient.GetFromJsonAsync<List<Subject>>("Subjects");

            return subjects ?? new List<Subject>();
        }


        public async Task<Subject?> GetSubjectAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Subject>($"Subjects/{id}");
        }


        public async Task CreateSubjectAsync(Subject subject)
        {
            var response = await _httpClient.PostAsJsonAsync("Subjects", subject);

            response.EnsureSuccessStatusCode();
        }


        public async Task UpdateSubjectAsync(Subject subject)
        {
            var response = await _httpClient.PutAsJsonAsync("Subjects", subject);

            response.EnsureSuccessStatusCode();
        }


        public async Task DeleteSubjectAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Subjects/{id}");

            response.EnsureSuccessStatusCode();
        }
    }
}