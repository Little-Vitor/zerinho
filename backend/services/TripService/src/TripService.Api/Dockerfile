# Build de contexto: raiz do repositório
# docker build -f backend/services/TripService/src/TripService.Api/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/services/TripService/src/TripService.Domain/TripService.Domain.csproj TripService.Domain/
COPY backend/services/TripService/src/TripService.Application/TripService.Application.csproj TripService.Application/
COPY backend/services/TripService/src/TripService.Infrastructure/TripService.Infrastructure.csproj TripService.Infrastructure/
COPY backend/services/TripService/src/TripService.Api/TripService.Api.csproj TripService.Api/
RUN dotnet restore TripService.Api/TripService.Api.csproj

COPY backend/services/TripService/src/ .
RUN dotnet publish TripService.Api/TripService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TripService.Api.dll"]
