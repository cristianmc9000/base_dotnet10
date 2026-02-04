using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WEB.Services;

public class TokenExpirationService : IDisposable
{
    private readonly AuthenticationStateProvider _authStateProvider;
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<TokenExpirationService> _logger;
    private Timer? _expirationTimer;
    private Timer? _checkTimer;

    public TokenExpirationService(
        AuthenticationStateProvider authStateProvider,
        IJSRuntime jsRuntime,
        ILogger<TokenExpirationService> logger)
    {
        _authStateProvider = authStateProvider;
        _jsRuntime = jsRuntime;
        _logger = logger;
    }

    public async Task StartMonitoringAsync()
    {
        try
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            
            if (authState.User.Identity?.IsAuthenticated == true)
            {
                var token = await GetTokenFromStorageAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    SetupExpirationTimer(token);
                    SetupPeriodicCheck();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al iniciar monitoreo de expiración de token");
        }
    }

    private void SetupExpirationTimer(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(token);
            
            var expClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "exp");
            if (expClaim != null && long.TryParse(expClaim.Value, out long exp))
            {
                var expirationTime = DateTimeOffset.FromUnixTimeSeconds(exp);
                var timeUntilExpiration = expirationTime - DateTimeOffset.Now;
                
                _logger.LogInformation("Token expira en: {TimeUntilExpiration} (a las {ExpirationTime})", 
                    timeUntilExpiration, expirationTime.ToLocalTime());

                if (timeUntilExpiration > TimeSpan.Zero)
                {
                    // Configurar timer para que se ejecute 1 minuto antes de la expiración
                    var timerDelay = timeUntilExpiration.Subtract(TimeSpan.FromMinutes(1));
                    if (timerDelay <= TimeSpan.Zero)
                    {
                        timerDelay = TimeSpan.FromSeconds(10); // Si ya está muy cerca, ejecutar en 10 segundos
                    }

                    _expirationTimer?.Dispose();
                    _expirationTimer = new Timer(async _ => await HandleTokenExpirationAsync(), 
                        null, timerDelay, Timeout.InfiniteTimeSpan);
                    
                    _logger.LogInformation("Timer de expiración configurado para ejecutarse en: {TimerDelay}", timerDelay);
                }
                else
                {
                    _logger.LogWarning("Token ya expirado, ejecutando logout inmediato");
                    _ = Task.Run(async () => await HandleTokenExpirationAsync());
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al configurar timer de expiración");
        }
    }

    private void SetupPeriodicCheck()
    {
        // Verificar cada 5 minutos si el token sigue siendo válido
        _checkTimer?.Dispose();
        _checkTimer = new Timer(async _ => await CheckTokenValidityAsync(), 
            null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
    }

    private async Task CheckTokenValidityAsync()
    {
        try
        {
            var token = await GetTokenFromStorageAsync();
            if (string.IsNullOrEmpty(token))
            {
                _logger.LogInformation("No hay token en storage, usuario no autenticado");
                return;
            }

            if (IsTokenExpired(token))
            {
                _logger.LogInformation("Token expirado detectado en verificación periódica");
                await HandleTokenExpirationAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en verificación periódica de token");
        }
    }

    private bool IsTokenExpired(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(token);
            
            var expClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "exp");
            if (expClaim != null && long.TryParse(expClaim.Value, out long exp))
            {
                var expirationTime = DateTimeOffset.FromUnixTimeSeconds(exp);
                return DateTimeOffset.Now >= expirationTime;
            }
            
            return true; // Si no puede leer la expiración, asumir que está expirado
        }
        catch
        {
            return true; // Si hay error, asumir que está expirado
        }
    }

    private async Task<string?> GetTokenFromStorageAsync()
    {
        try
        {
            return await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", "authToken");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener token del localStorage");
            return null;
        }
    }

    private async Task HandleTokenExpirationAsync()
    {
        try
        {
            _logger.LogInformation("Manejando expiración de token - cerrando sesión");
            
            // Limpiar localStorage
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
            
            // Mostrar notificación al usuario usando showAlert en lugar de alert
            await _jsRuntime.InvokeVoidAsync("showAlert", "Su sesión ha expirado. Será redirigido al login.", "warning");
            
            // Esperar un momento antes de redirigir
            await Task.Delay(2000);
            
            // Redirigir al login en lugar de recargar la página
            await _jsRuntime.InvokeVoidAsync("eval", "window.location.href = '/login'");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al manejar expiración de token");
            // Fallback: recargar la página si hay error
            try
            {
                await _jsRuntime.InvokeVoidAsync("location.reload");
            }
            catch
            {
                // Si todo falla, al menos limpiar el token
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
            }
        }
    }

    public async Task<TimeSpan?> GetTimeUntilExpirationAsync()
    {
        try
        {
            var token = await GetTokenFromStorageAsync();
            if (string.IsNullOrEmpty(token))
                return null;

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(token);
            
            var expClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "exp");
            if (expClaim != null && long.TryParse(expClaim.Value, out long exp))
            {
                var expirationTime = DateTimeOffset.FromUnixTimeSeconds(exp);
                var timeUntilExpiration = expirationTime - DateTimeOffset.Now;
                
                return timeUntilExpiration > TimeSpan.Zero ? timeUntilExpiration : TimeSpan.Zero;
            }
            
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener tiempo hasta expiración");
            return null;
        }
    }

    public void Dispose()
    {
        _expirationTimer?.Dispose();
        _checkTimer?.Dispose();
    }
}