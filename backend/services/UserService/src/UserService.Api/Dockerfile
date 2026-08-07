# Build de contexto: raiz do repositório
# docker build -f backend/services/UserService/src/UserService.Api/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/services/UserService/src/UserService.Domain/UserService.Domain.csproj UserService.Domain/
COPY backend/services/UserService/src/UserService.Application/UserService.Application.csproj UserService.Application/
COPY backend/services/UserService/src/UserService.Infrastructure/UserService.Infrastructure.csproj UserService.Infrastructure/
COPY backend/services/UserService/src/UserService.Api/UserService.Api.csproj UserService.Api/
RUN dotnet restore UserService.Api/UserService.Api.csproj

COPY backend/services/UserService/src/ .
RUN dotnet publish UserService.Api/UserService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UserService.Api.dll"]
