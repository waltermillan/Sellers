# Build stage: restore first so the packages are cached between code changes
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY API/API.csproj API/
COPY Core/Core.csproj Core/
COPY Infrastructure/Infrastructure.csproj Infrastructure/
RUN dotnet restore API/API.csproj
COPY . .
RUN dotnet publish API/API.csproj --configuration Release --no-restore --output /app

# Runtime stage: only the ASP.NET Core runtime and the published files
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "API.dll"]
