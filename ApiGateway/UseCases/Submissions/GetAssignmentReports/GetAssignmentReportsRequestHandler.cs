using ApiGateway.UseCases;

namespace ApiGateway.UseCases.Submissions.GetAssignmentReports;

internal sealed class GetAssignmentReportsRequestHandler(IAnalysisService analysis) : IGetAssignmentReportsRequestHandler
{
    public AssignmentReportsResponse Handle(GetAssignmentReportsRequest request)
        => analysis.GetAssignmentReports(request.AssignmentId);
}