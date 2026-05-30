using CivicOS.BlazorApp.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CivicOS.BlazorApp.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly TokenStore _tokenStore;

        public ApiService(HttpClient http, TokenStore tokenStore)
        {
            _http = http;
            _tokenStore = tokenStore;
        }

        private void AttachToken()
        {
            var token = _tokenStore.GetToken();
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
        }

        public void SetToken(string token)
        {
            _tokenStore.SetToken(token);
        }

        public void ClearToken()
        {
            _tokenStore.ClearToken();
            _http.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<AuthResponse?> LoginAsync(LoginModel model)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/auth/login", model);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
            }
            catch { return null; }
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterModel model)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/auth/register", model);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<AuthResponse>();
            }
            catch { return null; }
        }

        public async Task<List<IncidentModel>> GetAllIncidentsAsync()
        {
            try
            {
                AttachToken();
                var result = await _http.GetFromJsonAsync<List<IncidentModel>>("api/incidents");
                return result ?? new List<IncidentModel>();
            }
            catch { return new List<IncidentModel>(); }
        }

        public async Task<List<IncidentModel>> GetMyIncidentsAsync()
        {
            try
            {
                AttachToken();
                var result = await _http.GetFromJsonAsync<List<IncidentModel>>("api/incidents/my");
                return result ?? new List<IncidentModel>();
            }
            catch { return new List<IncidentModel>(); }
        }

        public async Task<IncidentModel?> GetIncidentByIdAsync(Guid id)
        {
            try
            {
                AttachToken();
                return await _http.GetFromJsonAsync<IncidentModel>($"api/incidents/{id}");
            }
            catch { return null; }
        }

        public async Task<IncidentModel?> CreateIncidentAsync(CreateIncidentModel model)
        {
            try
            {
                AttachToken();
                var response = await _http.PostAsJsonAsync("api/incidents", model);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<IncidentModel>();
            }
            catch { return null; }
        }

        public async Task<IncidentModel?> UpdateStatusAsync(Guid id, UpdateStatusModel model)
        {
            try
            {
                AttachToken();
                var response = await _http.PutAsJsonAsync($"api/incidents/{id}/status", model);
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<IncidentModel>();
            }
            catch { return null; }
        }

        public async Task<AnalyticsSummary?> GetAnalyticsAsync()
        {
            try
            {
                AttachToken();
                return await _http.GetFromJsonAsync<AnalyticsSummary>("api/analytics/summary");
            }
            catch { return null; }
        }
        public async Task<IncidentModel?> ReportDuplicateAsync(Guid id)
        {
            try
            {
                AttachToken();
                var response = await _http.PostAsJsonAsync($"api/incidents/{id}/duplicate", new { });
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<IncidentModel>();
            }
            catch { return null; }
        }

        public async Task<List<AdminUser>> GetAdminsAsync()
        {
            try
            {
                AttachToken();
                var result = await _http.GetFromJsonAsync<List<AdminUser>>("api/users/admins");
                return result ?? new List<AdminUser>();
            }
            catch { return new List<AdminUser>(); }
        }
        public async Task<List<IncidentCommentModel>> GetCommentsAsync(Guid incidentId)
        {
            try
            {
                AttachToken();
                var result = await _http.GetFromJsonAsync<List<IncidentCommentModel>>($"api/incidents/{incidentId}/comments");
                return result ?? new List<IncidentCommentModel>();
            }
            catch { return new List<IncidentCommentModel>(); }
        }
        public async Task<List<AdminUser>> GetFieldAdminsAsync()
        {
            try
            {
                AttachToken();
                var result = await _http.GetFromJsonAsync<List<AdminUser>>("api/users/fieldadmins");
                return result ?? new List<AdminUser>();
            }
            catch { return new List<AdminUser>(); }
        }
        public async Task<List<IncidentModel>> GetPublicIncidentsAsync()
        {
            try
            {
                AttachToken();
                var result = await _http.GetFromJsonAsync<List<IncidentModel>>("api/incidents/public");
                return result ?? new List<IncidentModel>();
            }
            catch { return new List<IncidentModel>(); }
        }

        public async Task<IncidentCommentModel?> AddCommentAsync(Guid incidentId, string message)
        {
            try
            {
                AttachToken();
                var response = await _http.PostAsJsonAsync($"api/incidents/{incidentId}/comments", new { message });
                if (!response.IsSuccessStatusCode) return null;
                return await response.Content.ReadFromJsonAsync<IncidentCommentModel>();
            }
            catch { return null; }
        }

    }
}