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
COPY ["src/CourseService/CourseService.Controller/CourseService.Controller.csproj", "src/CourseService/CourseService.Controller/"]

COPY ["src/CourseService/CourseService.Application/CourseService.Application.csproj", "src/CourseService/CourseService.Application/"]

COPY ["src/CourseService/CourseService.Domain/CourseService.Domain.csproj", "src/CourseService/CourseService.Domain/"]

COPY ["src/CourseService/CourseService.Infrastructure/CourseService.Infrastructure.csproj", "src/CourseService/CourseService.Infrastructure/"]

COPY ["src/CourseService/CourseService.Contracts/CourseService.Contracts.csproj", "src/CourseService/CourseService.Contracts/"]

# Restore dependencies
RUN dotnet restore "src/CourseService/CourseService.Controller/CourseService.Controller.csproj"

# Copy source code
COPY . .

WORKDIR "/src/src/CourseService/CourseService.Controller"

# Publish application
FROM build AS publish

RUN dotnet publish "CourseService.Controller.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

# Final runtime image
FROM base AS final

WORKDIR /app

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "CourseService.Controller.dll"]
