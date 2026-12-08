using FileAnalysisService.UseCases.Build;

namespace FileAnalysisService.UseCases.Build.AnalyzeBuild;

public interface IAnalyzeBuildRequestHandler
{
    BuildReportResponse Handle(AnalyzeBuildRequest request);
}