using System.Net.Http.Json;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Authorization;
using WEB.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private readonly AuthenticationStateProvider _authStateProvider;
    private readonly TokenExpirationService _tokenExpirationService;

    public AuthService(
        HttpClient http, 
        IJSRuntime js, 
        AuthenticationStateProvider authStateProvider,
        TokenExpirationService tokenExpirationService)
    {
        _http = http;
        _js = js;
        _authStateProvider = authStateProvider;
        _tokenExpirationService = tokenExpirationService;
    }

    public async Task<bool> Login(string user, string pass)
    {
        var loginDto = new { Username = user, Password = pass };
        var response = await _http.PostAsJsonAsync("api/Auth/login", loginDto);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (result != null && !string.IsNullOrEmpty(result.token))
            {
                // Guardamos result.token (en minúscula como viene del API)
                await _js.InvokeVoidAsync("localStorage.setItem", "authToken", result.token);

                ((JwtAuthenticationStateProvider)_authStateProvider).NotifyUserAuthentication(result.token);
                
                // Iniciar monitoreo de expiración del token
                await _tokenExpirationService.StartMonitoringAsync();
                
                return true;
            }
        }

        // Si llega aquí, algo falló. Imprimimos el status para debug
        Console.WriteLine($"Error de Login: {response.StatusCode}");
        return false;
    }

    public async Task Logout()
    {
        await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
        ((JwtAuthenticationStateProvider)_authStateProvider).NotifyUserLogout();
    }
}