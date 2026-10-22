# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so the package layer is cached until a project file changes.
COPY NuGet.Config common.props ./
COPY src/SquadForge.Domain.Shared/SquadForge.Domain.Shared.csproj src/SquadForge.Domain.Shared/
COPY src/SquadForge.Domain/SquadForge.Domain.csproj src/SquadForge.Domain/
COPY src/SquadForge.Application.Contracts/SquadForge.Application.Contracts.csproj src/SquadForge.Application.Contracts/
COPY src/SquadForge.Application/SquadForge.Application.csproj src/SquadForge.Application/
COPY src/SquadForge.EntityFrameworkCore/SquadForge.EntityFrameworkCore.csproj src/SquadForge.EntityFrameworkCore/
COPY src/SquadForge.HttpApi/SquadForge.HttpApi.csproj src/SquadForge.HttpApi/
COPY host/SquadForge.Host.Shared/SquadForge.Host.Shared.csproj host/SquadForge.Host.Shared/
COPY host/SquadForge.HttpApi.Host/SquadForge.HttpApi.Host.csproj host/SquadForge.HttpApi.Host/
RUN dotnet restore host/SquadForge.HttpApi.Host/SquadForge.HttpApi.Host.csproj

COPY . .
RUN dotnet publish host/SquadForge.HttpApi.Host/SquadForge.HttpApi.Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
# The image's built-in unprivileged user; the app only writes to the console, Redis and the database.
USER $APP_UID
ENTRYPOINT ["dotnet", "SquadForge.HttpApi.Host.dll"]
