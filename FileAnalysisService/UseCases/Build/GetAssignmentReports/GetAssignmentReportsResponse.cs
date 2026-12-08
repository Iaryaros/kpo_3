using FileAnalysisService.UseCases.Build;

namespace FileAnalysisService.UseCases.Build.GetAssignmentReports;

public sealed record GetAssignmentReportsResponse(string AssignmentId, IReadOnlyList<BuildReportResponse> Reports);