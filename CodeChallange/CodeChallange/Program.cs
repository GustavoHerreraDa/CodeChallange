var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Habilitar CORS abierto temporalmente
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// IMPORTANTE: CORS antes de MapControllers
app.UseCors("AllowAll");

app.MapControllers();
app.MapGet("/", () => "Hello World!");

app.Run();
