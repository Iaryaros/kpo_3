namespace ApiGateway.UseCases.Submissions.SubmitWork;

public interface ISubmitWorkRequestHandler
{
    SubmitWorkResponse Handle(SubmitWorkRequest request);
}