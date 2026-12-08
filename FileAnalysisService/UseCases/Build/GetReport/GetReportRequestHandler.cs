using FileAnalysisService.Models;
using FileAnalysisService.UseCases;

namespace FileAnalysisService.UseCases.Build.GetReport;

internal sealed class GetReportRequestHandler(IBuildReportRepository reports) : IGetReportRequestHandler
{
    public BuildReportResponse? Handle(GetReportRequest request)
    {
        var report = reports.GetById(request.ReportId);
        return report is null
            ? null
            : new BuildReportResponse(report.Id, report.ArtifactId, report.AssignmentId, report.StudentId, report.Success, report.Details, report.CreatedAt);
    }
} 