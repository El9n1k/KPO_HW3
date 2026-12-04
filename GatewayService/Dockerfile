FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["GatewayService.UseCases/GatewayService.UseCases.csproj", "GatewayService.UseCases/"]
COPY ["GatewayService.Infrastructure/GatewayService.Infrastructure.csproj", "GatewayService.Infrastructure/"]
COPY ["GatewayService.Presentation/GatewayService.Presentation.csproj", "GatewayService.Presentation/"]
COPY ["GatewayService.Host/GatewayService.Host.csproj", "GatewayService.Host/"]

RUN dotnet restore "GatewayService.Host/GatewayService.Host.csproj"

COPY . .

WORKDIR "/src/GatewayService.Host"

RUN dotnet publish -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS publish
WORKDIR /app
COPY --from=build /out .

ENTRYPOINT ["dotnet", "GatewayService.Host.dll"]