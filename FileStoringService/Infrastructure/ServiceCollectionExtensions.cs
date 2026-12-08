using FileStoringService.Infrastructure.Data;
using FileStoringService.Infrastructure.Storage;
using FileStoringService.UseCases;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<JsonStorage<ArtifactDto>>(sp =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            var path = cfg["Storage:MetadataPath"] ?? "./data/artifacts.json";
            return new JsonStorage<ArtifactDto>(path);
        });

        services.AddSingleton<IFileStorage>(sp =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            var root = cfg["Storage:FilesRoot"] ?? "./data/files";
            return new LocalFileStorage(root);
        });

        services.AddScoped<IArtifactRepository, ArtifactRepository>();
        return services;
    }
}