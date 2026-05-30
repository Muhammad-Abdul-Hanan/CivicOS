using CivicOS.BlazorApp.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace CivicOS.BlazorApp.Services
{
    public class CivicAuthStateProvider : AuthenticationStateProvider
    {
        private AuthResponse? _currentUser;
        private readonly ApiService _apiService;

        public CivicAuthStateProvider(ApiService apiService)
        {
            _apiService = apiService;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            if (_currentUser == null)
            {
                var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                return Task.FromResult(new AuthenticationState(anonymous));
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, _currentUser.UserId.ToString()),
                new Claim(ClaimTypes.Name, _currentUser.FullName),
                new Claim(ClaimTypes.Email, _currentUser.Email),
                new Claim(ClaimTypes.Role, _currentUser.Role)
            };

            var identity = new ClaimsIdentity(claims, "CivicOSAuth");
            var user = new ClaimsPrincipal(identity);
            return Task.FromResult(new AuthenticationState(user));
        }

        public void Login(AuthResponse response)
        {
            _currentUser = response;
            _apiService.SetToken(response.Token);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void Logout()
        {
            _currentUser = null;
            _apiService.ClearToken();
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public AuthResponse? GetCurrentUser() => _currentUser;
    }
}