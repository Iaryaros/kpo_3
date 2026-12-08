FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Models/FileStoringService.Models.csproj", "Models/"]
COPY ["UseCases/FileStoringService.UseCases.csproj", "UseCases/"]
COPY ["Infrastructure/FileStoringService.Infrastructure.csproj", "Infrastructure/"]
COPY ["Presentation/FileStoringService.Presentation.csproj", "Presentation/"]
COPY ["Host/FileStoringService.Host.csproj", "Host/"]
RUN dotnet restore "Host/FileStoringService.Host.csproj"
COPY . .
WORKDIR "/src/Host"
RUN dotnet publish -c Release -o /out
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "FileStoringService.Host.dll"]