using ApiGateway.UseCases;

namespace ApiGateway.UseCases.Submissions.SubmitWork;

internal sealed class SubmitWorkRequestHandler(
    IFileStoringService fileStoring,
    IAnalysisService analysis,
    ISubmissionRepository submissions,
    TimeProvider timeProvider) : ISubmitWorkRequestHandler
{
    public SubmitWorkResponse Handle(SubmitWorkRequest request)
    {
        // Сохранить файл в Store
        var artifactId = fileStoring.Upload(request.Content, request.FileName, request.ContentType);

        // Синхронно прогнать анализ
        var report = analysis.Analyze(artifactId, request.AssignmentId, request.StudentId);

        // Зафиксировать сдачу
        var createdAt = timeProvider.GetUtcNow();
        var submission = submissions.Save(request.StudentId, request.AssignmentId, artifactId,
            report.ReportId, report.Success, report.Details, createdAt);

        return new SubmitWorkResponse(submission.Id, artifactId, report.ReportId, report.Success, report.Details);
    }
}