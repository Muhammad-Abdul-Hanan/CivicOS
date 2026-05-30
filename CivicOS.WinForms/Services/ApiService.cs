using CivicOS.WinForms.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace CivicOS.WinForms.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private string _token = string.Empty;
        private const string BaseUrl = "https://localhost:7272/";

        public ApiService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            _http = new HttpClient(handler) { BaseAddress = new Uri(BaseUrl) };
        }

        public void SetToken(string token)
        {
            _token = token;
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public bool HasToken => !string.IsNullOrEmpty(_token);

        public async Task<bool> IsOnlineAsync()
        {
            try
            {
                var response = await _http.GetAsync("api/auth/ping");
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<AuthResponse?> LoginAsync(string email, string password)
        {
            try
            {
                var body = JsonConvert.SerializeObject(new LoginRequest
                {
                    Email = email,
                    Password = password
                });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await _http.PostAsync("api/auth/login", content);
                if (!response.IsSuccessStatusCode) return null;
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AuthResponse>(json);
            }
            catch { return null; }
        }

        public async Task<List<IncidentResponse>> GetMyIncidentsAsync()
        {
            try
            {
                var response = await _http.GetAsync("api/incidents");
                if (!response.IsSuccessStatusCode) return new List<IncidentResponse>();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<IncidentResponse>>(json)
                       ?? new List<IncidentResponse>();
            }
            catch { return new List<IncidentResponse>(); }
        }

        public async Task<bool> UpdateStatusAsync(string incidentId, string newStatus, string note)
        {
            try
            {
                var body = JsonConvert.SerializeObject(new UpdateStatusRequest
                {
                    NewStatus = newStatus,
                    Note = note
                });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await _http.PutAsync($"api/incidents/{incidentId}/status", content);
                return response.IsSuccessStatusCode;
            }
            catch { return false; }
        }
    }
}