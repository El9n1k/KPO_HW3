FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["StoreService.Models/StoreService.Models.csproj", "StoreService.Models/"]
COPY ["StoreService.UseCases/StoreService.UseCases.csproj", "StoreService.UseCases/"]
COPY ["StoreService.Infrastructure/StoreService.Infrastructure.csproj", "StoreService.Infrastructure/"]
COPY ["StoreService.Presentation/StoreService.Presentation.csproj", "StoreService.Presentation/"]
COPY ["StoreService.Host/StoreService.Host.csproj", "StoreService.Host/"]

RUN dotnet restore "StoreService.Host/StoreService.Host.csproj"

COPY . .

WORKDIR "/src/StoreService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .

ENV Storage__DataPath=/app/data

ENTRYPOINT ["dotnet", "StoreService.Host.dll"]