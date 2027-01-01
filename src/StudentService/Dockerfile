# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

WORKDIR /app

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

USER app

# Build image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy project files
COPY ["src/StudentService/StudentService.Controller/StudentService.Controller.csproj", "src/StudentService/StudentService.Controller/"]

COPY ["src/StudentService/StudentService.Application/StudentService.Application.csproj", "src/StudentService/StudentService.Application/"]

COPY ["src/StudentService/StudentService.Domain/StudentService.Domain.csproj", "src/StudentService/StudentService.Domain/"]

COPY ["src/StudentService/StudentService.Infrastructure/StudentService.Infrastructure.csproj", "src/StudentService/StudentService.Infrastructure/"]

COPY ["src/StudentService/StudentService.Contracts/StudentService.Contracts.csproj", "src/StudentService/StudentService.Contracts/"]

# Restore dependencies
RUN dotnet restore "src/StudentService/StudentService.Controller/StudentService.Controller.csproj"

# Copy source code
COPY . .

WORKDIR "/src/src/StudentService/StudentService.Controller"

# Publish application
FROM build AS publish

RUN dotnet publish "StudentService.Controller.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# Final runtime image
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "StudentService.Controller.dll"]
