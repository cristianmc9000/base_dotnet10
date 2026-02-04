using Microsoft.AspNetCore.Components;
using WEB.Services;
using Application.DTOs;
using WEB.Layout;

namespace WEB.Pages;

public partial class Ejemplo : ComponentBase
{
    // [Inject] private FactPlanillaentidadService factPlanillaentidadService { get; set; } = default!;
    // [Inject] private ILogger<Reasignaciones> Logger { get; set; } = default!;

    [CascadingParameter] private MainLayoutBase? BaseComponent { get; set; }

    protected override void OnInitialized()
    {
        // Datos de ejemplo para el mockup
    }

    private async Task CargarPlanilla()
    {
        
            BaseComponent?.DialogShow("Advertencia", "Debe ingresar un código de planilla.", "warning");
            return;
        

        // // Usar método de conveniencia para confirmación
        // var confirmacion = await BaseComponent!.DialogConfirm(
        //     "Confirmar Carga",
        //     "¿Está seguro que desea cargar la planilla seleccionada?",
        //     "Sí, cargar",
        //     "Cancelar",
        //     "info"
        // );

        // if (!confirmacion)
        // {
        //     return; // Usuario canceló
        // }

        // Usar método de conveniencia para operación con loading
        // await BaseComponent.ExecuteWithLoadingAsync(async () =>
        // {
        try
        {
            BaseComponent?.LoadingShow("Cargando planilla...", "Por favor espere mientras se cargan los datos.");
            BaseComponent?.DialogShow("Advertencia", "Código de planilla ingresado no existe.", "warning");

            BaseComponent?.DialogShow("Advertencia", "La planilla no tiene beneficiarias asignadas.", "warning");

            StateHasChanged();

        }
        catch (Exception ex)
        {
            BaseComponent?.DialogShow("Error", $"Error en la operación: {ex.Message}", "error");
        }
        finally
        {
            BaseComponent?.LoadingHide();
        }

        // }, "Cargando planilla...", "Por favor espere mientras se cargan los datos.", "Planilla cargada correctamente");
    }



    private async Task Confirmar()
    {

        // Usar método de conveniencia para confirmación con operación
        var confirmacion = await BaseComponent!.DialogConfirm(
           "Confirmar Reasignación",
           $"¿Está seguro que desea confirmar?",
           "Sí, confirmar",
           "Cancelar",
           "warning"
       );

        if (!confirmacion)
        {
            return; // Usuario canceló
        }
        BaseComponent?.LoadingShow("Confirmando...", "Por favor espere mientras se confirma la operación.");
        try
        {
            // var resultado = await ejemploService.ConfirmarEjemplo(1);
            // if (!resultado.Success)
            // {
            //     BaseComponent?.DialogShow("Error", resultado.Message, "error");
            //     return;
            // }

            // BaseComponent?.DialogShow("Éxito", resultado.Message, "success");

        }
        catch (Exception ex)
        {
            BaseComponent?.DialogShow("Error", $"Error en la operación: {ex.Message}", "error");
        }
        finally
        {
            BaseComponent?.LoadingHide();
        }
    }

    //filtro de búsqueda
    // private void FiltrarBeneficiarias()
    // {
    //     if (string.IsNullOrWhiteSpace(busquedaBeneficiaria))
    //     {
    //         beneficiariasFiltradasDisponibles = beneficiariasDisponibles ?? new List<FactPersonaDto>();
    //     }
    //     else
    //     {
    //         var filtro = busquedaBeneficiaria.ToLower();
    //         beneficiariasFiltradasDisponibles = (beneficiariasDisponibles ?? new List<FactPersonaDto>()).Where(b =>
    //             (b.Cedula?.Contains(filtro, StringComparison.OrdinalIgnoreCase) ?? false) ||
    //             ((b.Nombre?.ToUpper() + " " + b.APaterno?.ToUpper() + " " + b.AMaterno?.ToUpper()).Contains(filtro, StringComparison.OrdinalIgnoreCase)) ||
    //             (!string.IsNullOrEmpty(b.Titular) && b.Titular.Contains(filtro, StringComparison.OrdinalIgnoreCase)) ||
    //             (!string.IsNullOrEmpty(b.CedulaTitular) && b.CedulaTitular.Contains(filtro, StringComparison.OrdinalIgnoreCase))
    //         ).ToList();
    //     }
    //     StateHasChanged();
    // }


}