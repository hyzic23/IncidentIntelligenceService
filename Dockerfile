FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["IncidentCopilotService.Api/IncidentCopilotService.Api.csproj", "IncidentCopilotService.Api/"]
RUN dotnet restore "IncidentCopilotService.Api/IncidentCopilotService.Api.csproj"
COPY . .
WORKDIR "/src/IncidentCopilotService.Api"
RUN dotnet build "./IncidentCopilotService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./IncidentCopilotService.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "IncidentCopilotService.Api.dll"]
