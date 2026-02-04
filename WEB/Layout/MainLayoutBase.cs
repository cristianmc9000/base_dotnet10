using Microsoft.AspNetCore.Components;
using WEB.Components;

namespace WEB.Layout;

/// <summary>
/// Clase base para MainLayout que combina LayoutComponentBase con funcionalidad de BasePageComponent
/// </summary>
public abstract class MainLayoutBase : LayoutComponentBase
{
    // ========== Componentes UI Reutilizables ==========
    protected MessageShow? MessageShowRef { get; set; }
    protected LoadingShow? LoadingShowRef { get; set; }
    protected SnackbarShow? SnackbarShowRef { get; set; }
    protected ConfirmationDialog? ConfirmDialogRef { get; set; }
    
    // ========== Métodos de Conveniencia ==========
    
    /// <summary>
    /// Muestra un mensaje modal
    /// </summary>
    public void DialogShow(string title, string message, string type = "info")
    {
        MessageShowRef?.Show(title, message, type);
    }
    
    /// <summary>
    /// Muestra una notificación snackbar
    /// <param name="message">Mensaje de la notificación</param>
    /// <param name="type">Tipo de notificación (info, success, warning, error)</param>
    /// <param name="duration">Duración en milisegundos</param>
    /// </summary>
    public void ToastShow(string message, string type = "info", int duration = 4000)
    {
        SnackbarShowRef?.Show(message, type, duration);
    }
    
    /// <summary>
    /// Muestra la pantalla de carga
    /// </summary>
    public void LoadingShow(string title = "Cargando...", string message = "")
    {
        LoadingShowRef?.Show(title, message);
    }
    
    /// <summary>
    /// Oculta la pantalla de carga
    /// </summary>
    public void LoadingHide()
    {
        LoadingShowRef?.Hide();
    }
    
    /// <summary>
    /// Muestra un diálogo de confirmación
    /// <param name="title">Título del diálogo</param>
    /// <param name="message">Mensaje del diálogo</param>
    /// <param name="confirmText">Texto del botón de confirmación</param>
    /// <param name="cancelText">Texto del botón de cancelación</param>
    /// <param name="type">Tipo de diálogo (info, warning, danger)</param>
    /// <returns>Task<bool> con el resultado de la confirmación</returns>
    /// </summary>
    public Task<bool> DialogConfirm(string title, string message, string confirmText = "Sí", string cancelText = "No", string type = "warning")
    {
        return ConfirmDialogRef!.ShowAsync(title, message, confirmText, cancelText, type);
    }
    
    // ========== Métodos de Conveniencia para Operaciones Comunes ==========
    
    /// <summary>
    /// Ejecuta una operación con loading automático y manejo de errores
    /// </summary>
    public async Task ExecuteWithLoadingAsync(Func<Task> operation, string loadingTitle = "Procesando...", string loadingMessage = "Por favor espere.", string successMessage = "Operación completada exitosamente")
    {
        try
        {
            LoadingShow(loadingTitle, loadingMessage);
            await operation();
            ToastShow(successMessage, "success");
        }
        catch (Exception ex)
        {
            DialogShow("Error", $"Error en la operación: {ex.Message}", "error");
        }
        finally
        {
            LoadingHide();
        }
    }
    
    /// <summary>
    /// Ejecuta una operación con confirmación previa, loading y manejo de errores
    /// </summary>
    public async Task ExecuteWithConfirmationAsync(
        Func<Task> operation, 
        string confirmTitle, 
        string confirmMessage, 
        string loadingTitle = "Procesando...", 
        string successMessage = "Operación completada exitosamente",
        string confirmType = "warning")
    {
        var confirmed = await DialogConfirm(confirmTitle, confirmMessage, "Sí", "Cancelar", confirmType);
        
        if (confirmed)
        {
            await ExecuteWithLoadingAsync(operation, loadingTitle, "Por favor espere.", successMessage);
        }
    }
}