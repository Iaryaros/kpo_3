using FileStoringService.Infrastructure;
using FileStoringService.Presentation.Endpoints;
using FileStoringService.UseCases;

var builder = WebApplication.CreateBuilder(args);

// Сервисы приложения
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOpenApi("api");
builder.Services.AddInfrastructure();
builder.Services.AddUseCases();

var app = builder.Build();

// Конвейер: OpenAPI + эндпоинты
app.MapOpenApi();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/api.json", "File Storing API"));
app.MapArtifactsEndpoints();
app.Run();