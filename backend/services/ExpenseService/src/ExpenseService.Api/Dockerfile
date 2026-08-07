# Build de contexto: raiz do repositório
# docker build -f backend/services/ExpenseService/src/ExpenseService.Api/Dockerfile .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY backend/services/ExpenseService/src/ExpenseService.Domain/ExpenseService.Domain.csproj ExpenseService.Domain/
COPY backend/services/ExpenseService/src/ExpenseService.Application/ExpenseService.Application.csproj ExpenseService.Application/
COPY backend/services/ExpenseService/src/ExpenseService.Infrastructure/ExpenseService.Infrastructure.csproj ExpenseService.Infrastructure/
COPY backend/services/ExpenseService/src/ExpenseService.Api/ExpenseService.Api.csproj ExpenseService.Api/
RUN dotnet restore ExpenseService.Api/ExpenseService.Api.csproj

COPY backend/services/ExpenseService/src/ .
RUN dotnet publish ExpenseService.Api/ExpenseService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
RUN mkdir -p /app/uploads
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ExpenseService.Api.dll"]
