using HWT.Api.Configuratie;
using HWT.EntityFramework;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is niet ingesteld.");

builder.Services.AddDbContext<ProjectdbContext>(options => options.UseNpgsql(connectionString));

builder.Services.DienstenRegistreren();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? throw new InvalidOperationException(
        "Configuratiefout: 'Cors:AllowedOrigins' ontbreekt in appsettings.json of de omgevingsvariabelen.");

if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException(
        "Configuratiefout: 'Cors:AllowedOrigins' moet minstens één geldige origin bevatten.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();