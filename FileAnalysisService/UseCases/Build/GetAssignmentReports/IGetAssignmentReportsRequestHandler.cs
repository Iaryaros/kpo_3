namespace FileAnalysisService.UseCases.Build.GetAssignmentReports;

public interface IGetAssignmentReportsRequestHandler
{
    GetAssignmentReportsResponse Handle(GetAssignmentReportsRequest request);
}