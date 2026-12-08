using ApiGateway.UseCases;

namespace ApiGateway.UseCases.Submissions.GetAssignmentReports;

public interface IGetAssignmentReportsRequestHandler
{
    AssignmentReportsResponse Handle(GetAssignmentReportsRequest request);
}