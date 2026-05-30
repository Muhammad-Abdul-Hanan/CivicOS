namespace CivicOS.BlazorApp.Services
{
    public class TokenStore
    {
        private string? _token;

        public void SetToken(string token) => _token = token;
        public void ClearToken() => _token = null;
        public string? GetToken() => _token;
    }
}