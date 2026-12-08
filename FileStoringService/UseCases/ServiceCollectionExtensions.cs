using FileStoringService.UseCases.Artifacts.GetArtifact;
using FileStoringService.UseCases.Artifacts.GetArtifactContent;
using FileStoringService.UseCases.Artifacts.UploadArtifact;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IUploadArtifactRequestHandler, UploadArtifactRequestHandler>();
        services.AddScoped<IGetArtifactRequestHandler, GetArtifactRequestHandler>();
        services.AddScoped<IGetArtifactContentRequestHandler, GetArtifactContentRequestHandler>();

        return services;
    }
}