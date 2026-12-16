# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Restore first, in its own layer, so source edits do not invalidate the NuGet cache.
COPY src/Pantry.Api/Pantry.Api.csproj src/Pantry.Api/
COPY src/Pantry.Domain/Pantry.Domain.csproj src/Pantry.Domain/
RUN dotnet restore src/Pantry.Api/Pantry.Api.csproj

# Publish. The MAUI project is deliberately not part of the image: it needs the
# maui-android workload and mobile artefacts never run server-side.
COPY src/ src/
RUN dotnet publish src/Pantry.Api/Pantry.Api.csproj \
        --configuration Release \
        --no-restore \
        --output /app \
        -p:UseAppHost=false \
    && rm -f /app/appsettings.Development.json

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

# Non-root user shipped with the image (uid 1654). The base image already sets
# ASPNETCORE_HTTP_PORTS=8080, so no URL configuration is needed here.
USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "Pantry.Api.dll"]
