using Microsoft.EntityFrameworkCore;
using Semana12.Models; // Saldrá una línea roja debajo temporalmente, es normal.

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar controladores manuales
builder.Services.AddControllers();

// 2. Habilitar Swagger UI (Reemplazando el OpenApi por defecto)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Configurar DbContext apuntando a tu máquina (ROG-STRIX-G16)
builder.Services.AddDbContext<DemoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// 4. Activar la interfaz visual de Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();