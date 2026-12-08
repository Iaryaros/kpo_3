using ApiGateway.UseCases.Submissions.GetAssignmentReports;
using ApiGateway.UseCases.Submissions.SubmitWork;
using Microsoft.Extensions.DependencyInjection;

namespace ApiGateway.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISubmitWorkRequestHandler, SubmitWorkRequestHandler>();
        services.AddScoped<IGetAssignmentReportsRequestHandler, GetAssignmentReportsRequestHandler>();
        return services;
    }
}