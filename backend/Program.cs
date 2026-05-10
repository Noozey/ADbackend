using Backend.Application.Interfaces;
using Backend.Application.Services;
using Backend.Infrastructure;
using Backend.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5100", "https://localhost:5101");

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IPartsRepository, PartsRepository>();
builder.Services.AddScoped<IPartsService, PartsService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();