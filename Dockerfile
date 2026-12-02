# Stage 1: Build and publish the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Restore dependencies separately to improve build caching.
COPY NuGet.Config ./
COPY BlogHub_API/BlogHub_API.csproj BlogHub_API/

RUN dotnet restore BlogHub_API/BlogHub_API.csproj

# Copy the API source code.
COPY BlogHub_API/ BlogHub_API/

# Publish the application in Release mode.
RUN dotnet publish BlogHub_API/BlogHub_API.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

# Stage 2: Production runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Configure the HTTP port.
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

# Copy only the published application.
COPY --from=build /app/publish .

# Run as a non-root user for improved security.
USER $APP_UID

ENTRYPOINT ["dotnet", "BlogHub_API.dll"]