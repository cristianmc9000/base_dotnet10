using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using WEB;
using BlazorBootstrap;
using System.Globalization;
using WEB.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Configurar cultura invariante
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Autenticación y autorización
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<WEB.Services.TokenExpirationService>();

// Configurar HttpClient
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5127/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });

// Servicios de la aplicación
builder.Services.AddScoped<EmpleadoresService>();
builder.Services.AddScoped<EmpleadosService>();

// Blazor Bootstrap
builder.Services.AddBlazorBootstrap();

await builder.Build().RunAsync();
