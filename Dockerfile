FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TestConfigApp/TestConfigApp.csproj", "TestConfigApp/"]
COPY ["TestConfig.Application/TestConfig.Application.csproj", "TestConfig.Application/"]
COPY ["TestConfig.Domain/TestConfig.Domain.csproj", "TestConfig.Domain/"]
COPY ["TestConfig.Infrastructure/TestConfig.Infrastructure.csproj", "TestConfig.Infrastructure/"]
RUN dotnet restore "TestConfigApp/TestConfigApp.csproj"
COPY . .
WORKDIR "/src/TestConfigApp"
RUN dotnet build "./TestConfigApp.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TestConfigApp.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TestConfigApp.dll"]
