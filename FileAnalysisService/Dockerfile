FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Models/FileAnalysisService.Models.csproj", "Models/"]
COPY ["UseCases/FileAnalysisService.UseCases.csproj", "UseCases/"]
COPY ["Infrastructure/FileAnalysisService.Infrastructure.csproj", "Infrastructure/"]
COPY ["Presentation/FileAnalysisService.Presentation.csproj", "Presentation/"]
COPY ["Host/FileAnalysisService.Host.csproj", "Host/"]
RUN dotnet restore "Host/FileAnalysisService.Host.csproj"
COPY . .
WORKDIR "/src/Host"
RUN dotnet publish -c Release -o /out
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileAnalysisService.Host.dll"]