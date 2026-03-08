using BlazorApp1.Components; 
using BlazorApp1.Data; 
using Microsoft.EntityFrameworkCore; 

var builder = WebApplication.CreateBuilder(args); 
// obiectul principal aplicatia

builder.WebHost.UseUrls("http://0.0.0.0:5253"); 


builder.Services.AddControllers(); 


builder.Services.AddEndpointsApiExplorer(); 
// Swagger
builder.Services.AddSwaggerGen(); 
// Swagger API in browser

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); 
// configurare Blazor pentru componente interactive

builder.Services.AddAntiforgery(); 
// protectie pentru impotriva atacurilor

builder.Services.AddHttpClient("ServerApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5253/");
}); 
// creez un HttpClient care face cereri catre server

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); 
//appsettings.json

builder.Services.AddDbContextFactory<AppDbContext>(opt =>
    opt.UseNpgsql(connectionString)); 
// configurez PostgreSQL

builder.Services.AddScoped<WorkService>(); 
// logica aplicatiei

builder.Services.AddCors(o =>
{
    o.AddPolicy("mobile", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
}); 
// permit accesul aplicatiei mobile la API

var app = builder.Build(); 
//aplicatia cu toate configuratiile

app.UseSwagger(); 
// activez Swagger

app.UseSwaggerUI(); 
// interfata grafica Swagger in browser

app.UseWebSockets(); 
// permit comunicarea prin WebSockets

app.UseStaticFiles(); 
// permit folosirea fisierelor statice (css, js, imagini)

app.UseRouting(); 
// activez sistemul de rutare

app.UseCors("mobile"); 
// aplic politica CORS pentru aplicatia mobila

app.UseAntiforgery(); 
// activez protectia antiforgery

app.MapControllers(); 
// conectez controller-ele la rutele HTTP

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(); 
// conectez aplicatia Blazor

app.Run(); 
// pornesc aplicatia