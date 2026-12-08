using FileAnalysisService.UseCases.Build;

namespace FileAnalysisService.UseCases.Build.GetReport;

public interface IGetReportRequestHandler
{
    BuildReportResponse? Handle(GetReportRequest request);
}