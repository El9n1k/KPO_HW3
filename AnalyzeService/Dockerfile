FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["AnalyzeService.Models/AnalyzeService.Models.csproj", "AnalyzeService.Models/"]
COPY ["AnalyzeService.UseCases/AnalyzeService.UseCases.csproj", "AnalyzeService.UseCases/"]
COPY ["AnalyzeService.Infrastructure/AnalyzeService.Infrastructure.csproj", "AnalyzeService.Infrastructure/"]
COPY ["AnalyzeService.Presentation/AnalyzeService.Presentation.csproj", "AnalyzeService.Presentation/"]
COPY ["AnalyzeService.Host/AnalyzeService.Host.csproj", "AnalyzeService.Host/"]

RUN dotnet restore "AnalyzeService.Host/AnalyzeService.Host.csproj"

COPY . .

WORKDIR "/src/AnalyzeService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .

ENV Storage__DataPath=/app/data

ENTRYPOINT ["dotnet", "AnalyzeService.Host.dll"]