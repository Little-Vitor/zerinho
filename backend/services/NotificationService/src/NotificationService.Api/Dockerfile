# Build de contexto: raiz do repositório
# docker build -f backend/services/NotificationService/src/NotificationService.Api/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/services/NotificationService/src/NotificationService.Domain/NotificationService.Domain.csproj NotificationService.Domain/
COPY backend/services/NotificationService/src/NotificationService.Application/NotificationService.Application.csproj NotificationService.Application/
COPY backend/services/NotificationService/src/NotificationService.Infrastructure/NotificationService.Infrastructure.csproj NotificationService.Infrastructure/
COPY backend/services/NotificationService/src/NotificationService.Api/NotificationService.Api.csproj NotificationService.Api/
RUN dotnet restore NotificationService.Api/NotificationService.Api.csproj

COPY backend/services/NotificationService/src/ .
RUN dotnet publish NotificationService.Api/NotificationService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NotificationService.Api.dll"]
