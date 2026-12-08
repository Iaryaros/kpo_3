using ApiGateway.Infrastructure.Data;
using ApiGateway.Infrastructure.ExternalServices.FileAnalysisService;
using ApiGateway.Infrastructure.ExternalServices.FileStoringService;
using ApiGateway.UseCases;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace ApiGateway.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<JsonStorage<SubmissionDto>>(sp =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            return new JsonStorage<SubmissionDto>(cfg["Storage:MetadataPath"] ?? "./data/submissions.json");
        });
        services.AddScoped<ISubmissionRepository, SubmissionRepository>();

        services.AddOptions<FileStoringApiOptions>().BindConfiguration("FileStoringApi");
        services.AddOptions<AnalysisApiOptions>().BindConfiguration("AnalysisApi");

        services.AddRefitClient<IFileStoringApi>().ConfigureHttpClient((sp, c) =>
            c.BaseAddress = new Uri(sp.GetRequiredService<IOptions<FileStoringApiOptions>>().Value.BaseUrl));
        services.AddRefitClient<IAnalysisApi>().ConfigureHttpClient((sp, c) =>
            c.BaseAddress = new Uri(sp.GetRequiredService<IOptions<AnalysisApiOptions>>().Value.BaseUrl));

        services.AddScoped<IFileStoringService, FileStoringClient>();
        services.AddScoped<IAnalysisService, AnalysisClient>();
        return services;
    }
}