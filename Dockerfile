# Builds the NikaTechShop API image in two stages:
#   1. "build" has the full .NET SDK and compiles the app.
#   2. "runtime" has only the ASP.NET runtime and the compiled files,
#      so the final image is small and contains no source code or SDK.

# ---------- Stage 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the project file first and restore NuGet packages.
# Docker caches this layer, so packages are downloaded again only
# when the .csproj changes, not on every code change.
COPY NikaTechShop/NikaTechShop.csproj NikaTechShop/
RUN dotnet restore NikaTechShop/NikaTechShop.csproj

# Now copy the rest of the source code and publish a Release build.
COPY NikaTechShop/ NikaTechShop/
RUN dotnet publish NikaTechShop/NikaTechShop.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

# ---------- Stage 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Take only the published output from the build stage.
COPY --from=build /app/publish .

# .NET images listen on port 8080 inside the container.
EXPOSE 8080

# Run as the built-in non-root user, not as root.
USER $APP_UID

ENTRYPOINT ["dotnet", "NikaTechShop.dll"]
