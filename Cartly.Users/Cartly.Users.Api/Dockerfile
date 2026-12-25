FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build context is the repository root (D:\Projects\Cartly):
#   docker build -f Cartly.Users/Cartly.Users.Api/Dockerfile -t cartly-users-api .
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Cartly.Users/Cartly.Users.Api/Cartly.Users.Api.csproj", "Cartly.Users/Cartly.Users.Api/"]
COPY ["Cartly.Users/Cartly.Users.Core/Cartly.Users.Core.csproj", "Cartly.Users/Cartly.Users.Core/"]
COPY ["Cartly.Users/Cartly.Users.Infrastructure/Cartly.Users.Infrastructure.csproj", "Cartly.Users/Cartly.Users.Infrastructure/"]
RUN dotnet restore "Cartly.Users/Cartly.Users.Api/Cartly.Users.Api.csproj"
COPY . .
WORKDIR "/src/Cartly.Users/Cartly.Users.Api"
RUN dotnet build "./Cartly.Users.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Cartly.Users.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cartly.Users.Api.dll"]
