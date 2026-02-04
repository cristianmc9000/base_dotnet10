using System.Net.Http.Json;
using System.Text.Json;
using Application.DTOs;
using Application.Features.Empleados.Commands;

namespace WEB.Services;

public class EmpleadosService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmpleadosService> _logger;

    public EmpleadosService(HttpClient httpClient, ILogger<EmpleadosService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<EmpleadoDto>> GetEmpleadosAsync(int? empleadorId = null)
    {
        try
        {
            var url = empleadorId.HasValue 
                ? $"api/empleados?empleadorId={empleadorId}" 
                : "api/empleados";
                
            _logger.LogInformation("Obteniendo empleados desde API: {Url}", url);
            var response = await _httpClient.GetFromJsonAsync<List<EmpleadoDto>>(url);
            return response ?? new List<EmpleadoDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener empleados");
            return new List<EmpleadoDto>();
        }
    }

    public async Task<EmpleadoDto?> CreateEmpleadoAsync(CreateEmpleadoCommand command)
    {
        try
        {
            _logger.LogInformation("Creando empleado: {Nombres} {Apellidos}", command.Nombres, command.Apellidos);
            var response = await _httpClient.PostAsJsonAsync("api/empleados", command);
            
            if (response.IsSuccessStatusCode)
            {
                var empleado = await response.Content.ReadFromJsonAsync<EmpleadoDto>();
                _logger.LogInformation("Empleado creado exitosamente: {Id}", empleado?.Id);
                return empleado;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("Error al crear empleado. Status: {Status}, Content: {Content}", 
                    response.StatusCode, errorContent);
                return null;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear empleado");
            return null;
        }
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/empleados/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al probar conexión con API de empleados");
            return false;
        }
    }
}