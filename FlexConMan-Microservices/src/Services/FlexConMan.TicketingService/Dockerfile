FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/FlexConMan.TicketingService/FlexConMan.TicketingService.csproj", "src/Services/FlexConMan.TicketingService/"]
COPY ["src/Shared/FlexConMan.Shared.Contracts/FlexConMan.Shared.Contracts.csproj", "src/Shared/FlexConMan.Shared.Contracts/"]
COPY ["src/Shared/FlexConMan.Shared.Infrastructure/FlexConMan.Shared.Infrastructure.csproj", "src/Shared/FlexConMan.Shared.Infrastructure/"]
RUN dotnet restore "src/Services/FlexConMan.TicketingService/FlexConMan.TicketingService.csproj"
COPY . .
WORKDIR "/src/src/Services/FlexConMan.TicketingService"
RUN dotnet build "FlexConMan.TicketingService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FlexConMan.TicketingService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FlexConMan.TicketingService.dll"]
