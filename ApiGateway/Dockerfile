FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Models/ApiGateway.Models.csproj", "Models/"]
COPY ["UseCases/ApiGateway.UseCases.csproj", "UseCases/"]
COPY ["Infrastructure/ApiGateway.Infrastructure.csproj", "Infrastructure/"]
COPY ["Presentation/ApiGateway.Presentation.csproj", "Presentation/"]
COPY ["Host/ApiGateway.Host.csproj", "Host/"]
RUN dotnet restore "Host/ApiGateway.Host.csproj"
COPY . .
WORKDIR "/src/Host"
RUN dotnet publish -c Release -o /out
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "ApiGateway.Host.dll"]