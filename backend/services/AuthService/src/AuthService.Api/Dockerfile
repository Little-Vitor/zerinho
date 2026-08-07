# Build de contexto: raiz do repositório
# docker build -f backend/services/AuthService/src/AuthService.Api/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/services/AuthService/src/AuthService.Domain/AuthService.Domain.csproj AuthService.Domain/
COPY backend/services/AuthService/src/AuthService.Application/AuthService.Application.csproj AuthService.Application/
COPY backend/services/AuthService/src/AuthService.Infrastructure/AuthService.Infrastructure.csproj AuthService.Infrastructure/
COPY backend/services/AuthService/src/AuthService.Api/AuthService.Api.csproj AuthService.Api/
RUN dotnet restore AuthService.Api/AuthService.Api.csproj

COPY backend/services/AuthService/src/ .
RUN dotnet publish AuthService.Api/AuthService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "AuthService.Api.dll"]
