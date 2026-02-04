using Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendSystemDownAlertAsync(string systemName, string url, string recipientEmail)
    {
        var subject = $"🚨 ALERTA: Sistema {systemName} CAÍDO";
        var body = GenerateSystemDownEmailBody(systemName, url);
        
        await SendEmailAsync(recipientEmail, subject, body);
        _logger.LogInformation("Alerta de sistema caído enviada para {SystemName} a {Email}", systemName, recipientEmail);
    }

    public async Task SendSystemRecoveredAlertAsync(string systemName, string url, string recipientEmail)
    {
        var subject = $"✅ RECUPERADO: Sistema {systemName} operativo";
        var body = GenerateSystemRecoveredEmailBody(systemName, url);
        
        await SendEmailAsync(recipientEmail, subject, body);
        _logger.LogInformation("Alerta de sistema recuperado enviada para {SystemName} a {Email}", systemName, recipientEmail);
    }

    public async Task SendHighLatencyAlertAsync(string systemName, double latency, double threshold, string recipientEmail)
    {
        var subject = $"⚠️ LATENCIA ALTA: Sistema {systemName}";
        var body = GenerateHighLatencyEmailBody(systemName, latency, threshold);
        
        await SendEmailAsync(recipientEmail, subject, body);
        _logger.LogInformation("Alerta de latencia alta enviada para {SystemName} a {Email}", systemName, recipientEmail);
    }

    public async Task SendTestEmailAsync(string recipientEmail)
    {
        try
        {
            _logger.LogInformation("Iniciando envío de email de prueba a: {Email}", recipientEmail);
            
            var subject = "✅ Prueba de Alertas - Sistema Status SEDEM";
            var body = GenerateTestEmailBody();
            
            await SendEmailAsync(recipientEmail, subject, body);
            _logger.LogInformation("Email de prueba enviado exitosamente a {Email}", recipientEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error en SendTestEmailAsync para {Email}", recipientEmail);
            throw;
        }
    }

    private async Task SendEmailAsync(string recipientEmail, string subject, string body)
    {
        try
        {
            _logger.LogInformation("Configurando cliente SMTP...");
            var smtpSettings = GetSmtpSettings();
            
            _logger.LogInformation("SMTP Config - Host: {Host}, Port: {Port}, SSL: {SSL}, From: {From}", 
                smtpSettings.Host, smtpSettings.Port, smtpSettings.EnableSsl, smtpSettings.FromEmail);
            
            using var client = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
            {
                EnableSsl = smtpSettings.EnableSsl,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(smtpSettings.Username, smtpSettings.Password)
            };

            _logger.LogInformation("Creando mensaje de email...");
            using var message = new MailMessage
            {
                From = new MailAddress(smtpSettings.FromEmail, smtpSettings.FromName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
                Priority = MailPriority.High
            };

            message.To.Add(recipientEmail);
            
            _logger.LogInformation("Enviando email a {Email}...", recipientEmail);
            await client.SendMailAsync(message);
            
            _logger.LogInformation("Email enviado exitosamente a {Email} desde {FromEmail}", recipientEmail, smtpSettings.FromEmail);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error detallado al enviar email a {Email}: {Message}", recipientEmail, ex.Message);
            throw;
        }
    }

    private SmtpSettings GetSmtpSettings()
    {
        try
        {
            var settings = new SmtpSettings
            {
                Host = _configuration["Email:Smtp:Host"] ?? "mail.subsidio.gob.bo",
                Port = int.Parse(_configuration["Email:Smtp:Port"] ?? "25"),
                EnableSsl = bool.Parse(_configuration["Email:Smtp:EnableSsl"] ?? "false"),
                Username = _configuration["Email:Smtp:Username"] ?? "udps_sifac_subsidio@sedem.gob.bo",
                Password = _configuration["Email:Smtp:Password"] ?? "YrJqn5QM#ECT",
                FromEmail = _configuration["Email:FromEmail"] ?? "udps_sifac_subsidio@sedem.gob.bo",
                FromName = _configuration["Email:FromName"] ?? "Sistema Status - Monitoreo SEDEM"
            };

            _logger.LogInformation("Configuración SMTP cargada - Host: {Host}, Port: {Port}, Username: {Username}", 
                settings.Host, settings.Port, settings.Username);

            return settings;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al cargar configuración SMTP");
            throw;
        }
    }

    private string GenerateSystemDownEmailBody(string systemName, string url)
    {
        return $@"
        <html>
        <body style='font-family: Arial, sans-serif; color: #333;'>
            <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                <div style='background-color: #dc3545; color: white; padding: 15px; border-radius: 5px; text-align: center;'>
                    <h2>🚨 ALERTA CRÍTICA - SISTEMA CAÍDO</h2>
                    <p style='margin: 0; font-size: 14px;'>SEDEM - Sistema de Monitoreo</p>
                </div>
                
                <div style='padding: 20px; background-color: #f8f9fa; margin: 20px 0; border-radius: 5px;'>
                    <h3>Detalles del Incidente:</h3>
                    <p><strong>Sistema Afectado:</strong> {systemName}</p>
                    <p><strong>URL:</strong> <a href='{url}' style='color: #007bff;'>{url}</a></p>
                    <p><strong>Fecha y Hora:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                    <p><strong>Estado:</strong> <span style='color: #dc3545; font-weight: bold;'>INACCESIBLE</span></p>
                </div>
                
                <div style='padding: 15px; background-color: #fff3cd; border-left: 4px solid #ffc107; margin: 20px 0;'>
                    <p><strong>⚠️ Acción Requerida:</strong></p>
                    <p>El sistema no está respondiendo correctamente. Se requiere verificación inmediata del estado del servidor y tomar las medidas correctivas necesarias.</p>
                </div>
                
                <div style='background-color: #e9ecef; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                    <h4 style='margin-top: 0;'>Pasos Recomendados:</h4>
                    <ol style='margin: 0; padding-left: 20px;'>
                        <li>Verificar conectividad de red</li>
                        <li>Revisar estado del servidor</li>
                        <li>Consultar logs del sistema</li>
                        <li>Contactar al equipo técnico si es necesario</li>
                    </ol>
                </div>
                
                <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6;'>
                    <p style='font-size: 12px; color: #666; margin: 0;'>
                        <strong>SEDEM</strong><br>
                        Sistema de Monitoreo Automático<br>
                        Este es un mensaje generado automáticamente
                    </p>
                </div>
            </div>
        </body>
        </html>";
    }

    private string GenerateSystemRecoveredEmailBody(string systemName, string url)
    {
        return $@"
        <html>
        <body style='font-family: Arial, sans-serif; color: #333;'>
            <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                <div style='background-color: #28a745; color: white; padding: 15px; border-radius: 5px; text-align: center;'>
                    <h2>✅ SISTEMA RECUPERADO</h2>
                    <p style='margin: 0; font-size: 14px;'>SEDEM - Sistema de Monitoreo</p>
                </div>
                
                <div style='padding: 20px; background-color: #f8f9fa; margin: 20px 0; border-radius: 5px;'>
                    <h3>Detalles de la Recuperación:</h3>
                    <p><strong>Sistema:</strong> {systemName}</p>
                    <p><strong>URL:</strong> <a href='{url}' style='color: #007bff;'>{url}</a></p>
                    <p><strong>Fecha y Hora:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                    <p><strong>Estado:</strong> <span style='color: #28a745; font-weight: bold;'>OPERATIVO</span></p>
                </div>
                
                <div style='padding: 15px; background-color: #d4edda; border-left: 4px solid #28a745; margin: 20px 0;'>
                    <p><strong>✅ Buenas Noticias:</strong></p>
                    <p>El sistema ha sido restaurado exitosamente y está funcionando con normalidad. Los servicios están disponibles para los usuarios.</p>
                </div>
                
                <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6;'>
                    <p style='font-size: 12px; color: #666; margin: 0;'>
                        <strong>SEDEM</strong><br>
                        Sistema de Monitoreo Automático<br>
                        Este es un mensaje generado automáticamente
                    </p>
                </div>
            </div>
        </body>
        </html>";
    }

    private string GenerateHighLatencyEmailBody(string systemName, double latency, double threshold)
    {
        return $@"
        <html>
        <body style='font-family: Arial, sans-serif; color: #333;'>
            <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                <div style='background-color: #ffc107; color: #212529; padding: 15px; border-radius: 5px; text-align: center;'>
                    <h2>⚠️ LATENCIA ALTA DETECTADA</h2>
                </div>
                
                <div style='padding: 20px; background-color: #f8f9fa; margin: 20px 0; border-radius: 5px;'>
                    <h3>Detalles del Rendimiento:</h3>
                    <p><strong>Sistema:</strong> {systemName}</p>
                    <p><strong>Latencia Actual:</strong> <span style='color: #ffc107; font-weight: bold;'>{latency:F0} ms</span></p>
                    <p><strong>Umbral Configurado:</strong> {threshold:F0} ms</p>
                    <p><strong>Fecha y Hora:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                </div>
                
                <div style='padding: 15px; background-color: #fff3cd; border-left: 4px solid #ffc107; margin: 20px 0;'>
                    <p><strong>Recomendación:</strong></p>
                    <p>El sistema está experimentando tiempos de respuesta elevados. Considere revisar la carga del servidor y optimizar el rendimiento.</p>
                </div>
                
                <div style='text-align: center; margin-top: 30px; font-size: 12px; color: #666;'>
                    <p>Este es un mensaje automático del Sistema de Monitoreo Status</p>
                </div>
            </div>
        </body>
        </html>";
    }

    private string GenerateTestEmailBody()
    {
        return $@"
        <html>
        <body style='font-family: Arial, sans-serif; color: #333;'>
            <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                <div style='background-color: #17a2b8; color: white; padding: 15px; border-radius: 5px; text-align: center;'>
                    <h2>✅ PRUEBA DE ALERTAS</h2>
                    <p style='margin: 0; font-size: 14px;'>SEDEM - Sistema de Monitoreo</p>
                </div>
                
                <div style='padding: 20px; background-color: #f8f9fa; margin: 20px 0; border-radius: 5px;'>
                    <h3>Configuración de Alertas Exitosa</h3>
                    <p>Este es un email de prueba para verificar que las alertas por correo electrónico están funcionando correctamente en el sistema de monitoreo de SEDEM.</p>
                    <p><strong>Fecha y Hora de Prueba:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
                </div>
                
                <div style='padding: 15px; background-color: #d1ecf1; border-left: 4px solid #17a2b8; margin: 20px 0;'>
                    <p><strong>¡Configuración Exitosa!</strong></p>
                    <p>Si recibiste este email, significa que las alertas están configuradas correctamente. Recibirás notificaciones automáticas cuando:</p>
                    <ul style='margin: 10px 0; padding-left: 20px;'>
                        <li><strong>Un sistema se caiga:</strong> Alerta inmediata de sistema inaccesible</li>
                        <li><strong>Un sistema se recupere:</strong> Confirmación de restauración del servicio</li>
                        <li><strong>Se detecte latencia alta:</strong> Advertencia de rendimiento degradado (si está habilitado)</li>
                    </ul>
                </div>
                
                <div style='background-color: #e9ecef; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                    <h4 style='margin-top: 0; color: #495057;'>Sistemas Monitoreados:</h4>
                    <p style='margin: 0; font-size: 14px; color: #6c757d;'>
                        • UNISUB - Universal Subsidio<br>
                        • DESPACHO - Sistema de Despacho<br>
                        • SERVICIOS BJA - Bono Juana Azurduy<br>
                        • Y otros sistemas críticos de SEDEM
                    </p>
                </div>
                
                <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #dee2e6;'>
                    <p style='font-size: 12px; color: #666; margin: 0;'>
                        <strong>SEDEM</strong><br>
                        Sistema de Monitoreo Automático<br>
                        Correo enviado desde: udps_sifac_subsidio@sedem.gob.bo
                    </p>
                </div>
            </div>
        </body>
        </html>";
    }

    private class SmtpSettings
    {
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public bool EnableSsl { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string FromEmail { get; set; } = "";
        public string FromName { get; set; } = "";
    }
}