using Microsoft.EntityFrameworkCore;
using ProjectAether3D.Data;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios ─────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Project Aether 3D API",
        Version = "v1",
        Description = "Backend del videojuego educativo Project Aether 3D"
    });
});

// ── Pipeline ──────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Project Aether 3D v1");
        // Se eliminó c.RoutePrefix = string.Empty; para que abra en /swagger
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();