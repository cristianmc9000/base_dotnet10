using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations.ApplicationDbContext
{
    /// <inheritdoc />
    public partial class AddSystemSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "system_settings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    setting_key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    setting_value = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_system = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    usuario_creacion = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    usuario_modificacion = table.Column<string>(type: "text", nullable: true),
                    fecha_modificacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_settings", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "system_settings",
                columns: new[] { "id", "category", "description", "is_active", "is_system", "setting_key", "setting_value", "fecha_creacion", "fecha_modificacion", "usuario_creacion", "usuario_modificacion" },
                values: new object[,]
                {
                    { 1, "Monitoring", "Intervalo de verificación global en minutos", true, true, "DefaultCheckIntervalMinutes", "5", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 2, "Monitoring", "Tiempo máximo de espera por respuesta", true, true, "ConnectionTimeoutSeconds", "30", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 3, "Monitoring", "Número de reintentos antes de marcar como caído", true, true, "RetryAttempts", "2", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 4, "Monitoring", "Días que se mantienen los registros históricos", true, true, "LogRetentionDays", "30", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 5, "Alerts", "Habilitar alertas por email", true, true, "EnableEmailAlerts", "false", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 6, "Alerts", "Email para recibir alertas", true, true, "AlertEmail", "", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 7, "Alerts", "Latencia que dispara alerta en milisegundos", true, true, "LatencyThresholdMs", "1000", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 8, "Alerts", "Habilitar alertas por Slack", true, true, "EnableSlackAlerts", "false", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 9, "Alerts", "URL del webhook de Slack", true, true, "SlackWebhookUrl", "", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 10, "Dashboard", "Frecuencia de actualización del dashboard", true, true, "DashboardRefreshSeconds", "30", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 11, "Dashboard", "Número de sistemas mostrados por página", true, true, "SystemsPerPage", "10", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 12, "Dashboard", "Mostrar gráficos de latencia en tiempo real", true, true, "ShowLatencyCharts", "true", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 13, "Dashboard", "Mostrar historial de disponibilidad", true, true, "ShowUptimeHistory", "true", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 14, "Notifications", "Habilitar notificaciones del navegador", true, true, "EnableBrowserNotifications", "false", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 15, "Notifications", "Notificar cuando un sistema se cae", true, true, "NotifyOnSystemDown", "true", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 16, "Notifications", "Notificar cuando un sistema se recupera", true, true, "NotifyOnSystemRecovered", "true", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 17, "Notifications", "Notificar por alta latencia", true, true, "NotifyOnHighLatency", "false", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 18, "Maintenance", "Habilitar limpieza automática de logs", true, true, "EnableAutoCleanup", "true", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 19, "Maintenance", "Intervalo de limpieza automática en horas", true, true, "CleanupIntervalHours", "24", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 20, "Maintenance", "Habilitar modo de mantenimiento", true, true, "EnableSystemMaintenance", "false", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 21, "Security", "Tiempo de expiración de sesión en minutos", true, true, "SessionTimeoutMinutes", "60", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 22, "Security", "Requerir contraseñas seguras", true, true, "RequireStrongPasswords", "true", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 23, "Security", "Máximo número de intentos de login", true, true, "MaxLoginAttempts", "5", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 24, "Security", "Duración del bloqueo en minutos", true, true, "LockoutDurationMinutes", "15", new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "system_settings");
        }
    }
}
