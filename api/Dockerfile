# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["ExpertUnis.csproj", "."]
RUN dotnet restore "ExpertUnis.csproj"

# Copy source code
COPY . .

# Build the project
RUN dotnet build "ExpertUnis.csproj" -c Release -o /app/build

# Publish the project
FROM build AS publish
RUN dotnet publish "ExpertUnis.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Copy published files
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 5001
ENV ASPNETCORE_URLS=https://+:5001
ENV ASPNETCORE_ENVIRONMENT=Production

# Create log directory
RUN mkdir -p /app/logs

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
  CMD curl -f https://localhost:5001/health || exit 1

ENTRYPOINT ["dotnet", "ExpertUnis.dll"]
