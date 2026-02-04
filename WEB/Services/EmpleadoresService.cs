using System.Net.Http.Json;
using System.Text.Json;
using Application.DTOs;
using Application.Features.Empleadores.Commands;

namespace WEB.Services;

public class EmpleadoresService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmpleadoresService> _logger;

    public EmpleadoresService(HttpClient httpClient, ILogger<EmpleadoresService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<EmpleadorDto>> GetEmpleadoresAsync()
    {
        try
        {
            _logger.LogInformation("Obteniendo empleadores desde API");
            var response = await _httpClient.GetFromJsonAsync<List<EmpleadorDto>>("api/empleadores");
            return response ?? new List<EmpleadorDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener empleadores");
            return new List<EmpleadorDto>();
        }
    }

    public async Task<EmpleadorDto?> CreateEmpleadorAsync(CreateEmpleadorCommand command)
    {
        try
        {
            _logger.LogInformation("Creando empleador: {RazonSocial}", command.RazonSocial);
            var response = await _httpClient.PostAsJsonAsync("api/empleadores", command);
            
            if (response.IsSuccessStatusCode)
            {
                var empleador = await response.Content.ReadFromJsonAsync<EmpleadorDto>();
                _logger.LogInformation("Empleador creado exitosamente: {Id}", empleador?.Id);
                return empleador;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Error al crear empleador. Status: {Status}, Content: {Content}", 
                    response.StatusCode, errorContent);
                return null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear empleador");
            return null;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/empleadores/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al probar conexión con API de empleadores");
            return false;
        }
    }
}