FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/ProjectHub.Api/ProjectHub.Api.csproj ./ProjectHub.Api/
RUN dotnet restore ./ProjectHub.Api/ProjectHub.Api.csproj

COPY backend/ProjectHub.Api/ ./ProjectHub.Api/
RUN dotnet publish ./ProjectHub.Api/ProjectHub.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProjectHub.Api.dll"]
