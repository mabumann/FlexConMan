FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Frontend/FlexConMan.Bff/FlexConMan.Bff.csproj", "src/Frontend/FlexConMan.Bff/"]
COPY ["src/Shared/FlexConMan.Shared.Contracts/FlexConMan.Shared.Contracts.csproj", "src/Shared/FlexConMan.Shared.Contracts/"]
RUN dotnet restore "src/Frontend/FlexConMan.Bff/FlexConMan.Bff.csproj"
COPY . .
WORKDIR "/src/src/Frontend/FlexConMan.Bff"
RUN dotnet build "FlexConMan.Bff.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FlexConMan.Bff.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FlexConMan.Bff.dll"]
