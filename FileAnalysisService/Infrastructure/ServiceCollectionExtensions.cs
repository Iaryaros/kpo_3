using FileAnalysisService.Infrastructure.Data;
using FileAnalysisService.Infrastructure.ExternalServices.FileStoringService;
using FileAnalysisService.UseCases;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace FileAnalysisService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<JsonStorage<BuildReportDto>>(sp =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            var path = cfg["Storage:MetadataPath"] ?? "./data/reports.json";
            return new JsonStorage<BuildReportDto>(path);
        });

        services.AddScoped<IBuildReportRepository, BuildReportRepository>();

        services.AddOptions<FileStoringApiOptions>().BindConfiguration("FileStoringApi");

        services.AddRefitClient<IFileStoringApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<FileStoringApiOptions>>();
                client.BaseAddress = new Uri(o.Value.BaseUrl);
            });

        services.AddScoped<IFileStoringService, FileStoringClient>();

        return services;
    }
}