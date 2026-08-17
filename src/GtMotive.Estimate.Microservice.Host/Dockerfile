# Imagen de runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0.12-focal-amd64 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Imagen de compilación
FROM mcr.microsoft.com/dotnet/sdk:6.0.404-focal-amd64 AS build
WORKDIR /src

COPY . .

RUN dotnet restore \
    "src/GtMotive.Estimate.Microservice.Host/GtMotive.Estimate.Microservice.Host.csproj"

RUN dotnet publish \
    "src/GtMotive.Estimate.Microservice.Host/GtMotive.Estimate.Microservice.Host.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Imagen final
FROM base AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "GtMotive.Estimate.Microservice.Host.dll"]