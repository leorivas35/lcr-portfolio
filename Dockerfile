# syntax=docker/dockerfile:1

# ---------- Stage 1: Build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy only the project files first so the restore layer is cached
# until a dependency changes.
COPY LCR_API/LCR_API.csproj                       LCR_API/
COPY LCR_Application/LCR_Application.csproj       LCR_Application/
COPY LCR_Domain/LCR_Domain.csproj                 LCR_Domain/
COPY LCR_Infrastructure/LCR_Infrastructure.csproj LCR_Infrastructure/
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet restore "LCR_API/LCR_API.csproj"

# Copy the full source of the projects the API needs (tests and docs stay out).
COPY LCR_API/            LCR_API/
COPY LCR_Application/    LCR_Application/
COPY LCR_Domain/         LCR_Domain/
COPY LCR_Infrastructure/ LCR_Infrastructure/
RUN --mount=type=cache,id=nuget,target=/root/.nuget/packages \
    dotnet publish "LCR_API/LCR_API.csproj" \
        -c "$BUILD_CONFIGURATION" \
        -o /app/publish \
        --no-restore \
        /p:UseAppHost=false

# ---------- Stage 2: Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_NOLOGO=true
EXPOSE 8080

COPY --from=build --chown=$APP_UID /app/publish .

# The official .NET images ship a non-root "app" user; run as it.
USER $APP_UID

# Honors a platform-provided $PORT (Render, Railway, Cloud Run...), defaulting to 8080.
ENTRYPOINT ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-8080} exec dotnet LCR_API.dll"]
