FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OsitoPolar.ApiGateway/API-Gateway/API-Gateway/API-Gateway.csproj", "OsitoPolar.ApiGateway/API-Gateway/API-Gateway/"]
RUN dotnet restore "OsitoPolar.ApiGateway/API-Gateway/API-Gateway/API-Gateway.csproj"
COPY OsitoPolar.ApiGateway/API-Gateway/API-Gateway/ OsitoPolar.ApiGateway/API-Gateway/API-Gateway/
WORKDIR "/src/OsitoPolar.ApiGateway/API-Gateway/API-Gateway"
RUN dotnet build "API-Gateway.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "API-Gateway.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "API-Gateway.dll"]
