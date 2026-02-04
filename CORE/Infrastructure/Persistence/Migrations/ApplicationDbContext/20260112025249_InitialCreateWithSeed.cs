using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations.ApplicationDbContext
{
    /// <inheritdoc />
    public partial class InitialCreateWithSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "monitored_systems",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    url_domain = table.Column<string>(type: "text", nullable: false),
                    url_api = table.Column<string>(type: "text", nullable: true),
                    has_token = table.Column<bool>(type: "boolean", nullable: false),
                    token = table.Column<string>(type: "text", nullable: true),
                    check_interval_minutes = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    usuario_creacion = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    usuario_modificacion = table.Column<string>(type: "text", nullable: true),
                    fecha_modificacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_monitored_systems", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "text", nullable: false),
                    password = table.Column<string>(type: "text", nullable: false),
                    estado = table.Column<bool>(type: "boolean", nullable: false),
                    usuario_creacion = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    usuario_modificacion = table.Column<string>(type: "text", nullable: true),
                    fecha_modificacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_health_logs",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    system_id = table.Column<int>(type: "integer", nullable: false),
                    check_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    is_domain_up = table.Column<bool>(type: "boolean", nullable: false),
                    response_time_domain_ms = table.Column<double>(type: "double precision", nullable: true),
                    status_code_domain = table.Column<int>(type: "integer", nullable: true),
                    is_api_up = table.Column<bool>(type: "boolean", nullable: false),
                    response_time_api_ms = table.Column<double>(type: "double precision", nullable: true),
                    status_code_api = table.Column<int>(type: "integer", nullable: true),
                    usuario_creacion = table.Column<string>(type: "text", nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    usuario_modificacion = table.Column<string>(type: "text", nullable: true),
                    fecha_modificacion = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_health_logs", x => x.id);
                    table.ForeignKey(
                        name: "FK_system_health_logs_monitored_systems_system_id",
                        column: x => x.system_id,
                        principalTable: "monitored_systems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "monitored_systems",
                columns: new[] { "id", "check_interval_minutes", "has_token", "is_active", "name", "token", "url_api", "url_domain", "fecha_creacion", "fecha_modificacion", "usuario_creacion", "usuario_modificacion" },
                values: new object[,]
                {
                    { 1, 5, false, true, "UNISUB", null, "Unisub/checkUnisub", "https://universal.subsidio.gob.bo/", new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 2, 5, false, true, "DESPACHO", null, "Despacho/checkDespacho", "https://despacho.subsidio.gob.bo/", new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null },
                    { 3, 5, true, true, "SERVICIOS BJA", "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJVc3VhcmlvIjoic2VkZW0uc2VkZW0zNjM3MTgiLCJFbWFpbCI6InNlZGVtQGNvcnJlby5jb20iLCJ1c2VyX25hbWUiOiJzZWRlbS5zZWRlbTM2MzcxOCIsIlNlZ3VuZG9BcGVsbGlkbyI6IlNFREVNIiwiUHJpbWVyQXBlbGxpZG8iOiJTRURFTSIsImF1dGhvcml0aWVzIjpbIlJPTF9BUFAtUEJKQV9ST0wgU0VERU0iXSwiY2xpZW50X2lkIjoic3NvYWRtaW4iLCJOb21icmVzIjoiU0VERU0iLCJpZHAiOjM2MzcxOCwiZm90byI6bnVsbCwic2NvcGUiOlsicmVhZCIsIndyaXRlIl0sImlkdSI6NjU3LCJleHAiOjE3MzU2NjA3OTAsImp0aSI6IjgyMjYzMWM4LWYyN2QtNDRkOS05YzRhLTVkN2QzYjI3Mzk5YyJ9.HNxvCeJhWHFc0dkGocFcweMqW1TuOnd5v8qING_Ex4xmh9aoeGcdNkff6Uv62-HjCFmNuw1NjShx0UAzn5lbSdSgP6oENfiWJYjDprJrqjyECtuIf8P_eO-xcABsKRkPUddieqQxwv9D2ksRX6ZRbIycHN-8AH_DQRNiHyygErcIKMfavVAQR11tOg4Ibhd3TocPJIF7gbp_peG2BAV1XspBfPWMfNw3KRArdV2I-5w0DbLbNTGvHrOv63huwXO1jUQ3VM-FJ8RGgOeftIXfMsPrS6KsQWee8FEtVvZZQRIRgyoiUO3hKAU4cbsx4r6sicupWLs5SNB1xS_UNV4Qng", "https://sibja.bja.gob.bo:8788/app-servicios/api/v1/beneficiaria/6358113", "https://sibja.bja.gob.bo:8788/app-servicios/swagger-ui/index.html", new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_system_health_logs_system_id",
                table: "system_health_logs",
                column: "system_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "system_health_logs");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "monitored_systems");
        }
    }
}
