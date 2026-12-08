using System.IO;
using System.IO.Compression;

namespace FileAnalysisService.UseCases.Build;

internal static class BuildHeuristic
{
    public static (bool Success, string Details) Analyze(byte[] content)
    {
        if (content.Length == 0)
            return (false, "File is empty (0 bytes)");

        // ZIP-архивы начинаются с сигнатуры "PK"
        var isZip = content.Length >= 2 && content[0] == (byte)'P' && content[1] == (byte)'K';
        if (isZip)
        {
            try
            {
                using var ms = new MemoryStream(content);
                using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
                var hasProject = zip.Entries.Any(e =>
                    e.FullName.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase) ||
                    e.FullName.EndsWith(".sln", StringComparison.OrdinalIgnoreCase) ||
                    e.FullName.EndsWith(".slnx", StringComparison.OrdinalIgnoreCase));
                return hasProject
                    ? (true, "ZIP contains a .NET project file (.csproj/.sln/.slnx)")
                    : (false, "ZIP has no .csproj/.sln/.slnx inside");
            }
            catch (Exception ex)
            {
                return (false, $"Could not read ZIP: {ex.Message}");
            }
        }

        return (true, $"File accepted ({content.Length} bytes)");
    }
}