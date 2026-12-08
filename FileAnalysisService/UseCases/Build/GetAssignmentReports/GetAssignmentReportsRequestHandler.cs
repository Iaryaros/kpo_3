using FileAnalysisService.Models;
using FileAnalysisService.UseCases;

namespace FileAnalysisService.UseCases.Build.GetAssignmentReports;

internal sealed class GetAssignmentReportsRequestHandler(IBuildReportRepository reports) : IGetAssignmentReportsRequestHandler
{
    public GetAssignmentReportsResponse Handle(GetAssignmentReportsRequest request)
    {
        var list = reports.GetByAssignment(request.AssignmentId);
        var items = list
            .Select(r => new BuildReportResponse(r.Id, r.ArtifactId, r.AssignmentId, r.StudentId, r.Success, r.Details, r.CreatedAt))
            .ToList();

        return new GetAssignmentReportsResponse(request.AssignmentId, items);
    }
}