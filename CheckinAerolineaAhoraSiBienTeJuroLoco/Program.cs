using CheckinAerolineaAhoraSiBienTeJuroLoco;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Modelos;
using CheckinAerolineaAhoraSiBienTeJuroLoco.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

//conecta la interfaz IPasajeroRepository con la implementación PasajeroRepositoryArchivo
builder.Services.AddSingleton<IPasajeroRepository, PasajeroRepositoryArchivo>();

// agrega los servicios de PasajeroService, CheckInService y EquipajeService al contenedor de servicios
builder.Services.AddScoped<PasajeroService>();
builder.Services.AddScoped<CheckInService>();
builder.Services.AddScoped<EquipajeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
