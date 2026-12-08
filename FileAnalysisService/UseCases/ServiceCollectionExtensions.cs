using FileAnalysisService.UseCases.Build.AnalyzeBuild;
using FileAnalysisService.UseCases.Build.GetAssignmentReports;
using FileAnalysisService.UseCases.Build.GetReport;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysisService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAnalyzeBuildRequestHandler, AnalyzeBuildRequestHandler>();
        services.AddScoped<IGetReportRequestHandler, GetReportRequestHandler>();
        services.AddScoped<IGetAssignmentReportsRequestHandler, GetAssignmentReportsRequestHandler>();
        return services;
    }
}