FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/FlexConMan.ConferenceService/FlexConMan.ConferenceService.csproj", "src/Services/FlexConMan.ConferenceService/"]
COPY ["src/Shared/FlexConMan.Shared.Contracts/FlexConMan.Shared.Contracts.csproj", "src/Shared/FlexConMan.Shared.Contracts/"]
COPY ["src/Shared/FlexConMan.Shared.Infrastructure/FlexConMan.Shared.Infrastructure.csproj", "src/Shared/FlexConMan.Shared.Infrastructure/"]
RUN dotnet restore "src/Services/FlexConMan.ConferenceService/FlexConMan.ConferenceService.csproj"
COPY . .
WORKDIR "/src/src/Services/FlexConMan.ConferenceService"
RUN dotnet build "FlexConMan.ConferenceService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FlexConMan.ConferenceService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FlexConMan.ConferenceService.dll"]
