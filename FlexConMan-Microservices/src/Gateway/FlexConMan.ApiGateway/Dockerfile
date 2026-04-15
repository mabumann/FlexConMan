FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Gateway/FlexConMan.ApiGateway/FlexConMan.ApiGateway.csproj", "src/Gateway/FlexConMan.ApiGateway/"]
RUN dotnet restore "src/Gateway/FlexConMan.ApiGateway/FlexConMan.ApiGateway.csproj"
COPY . .
WORKDIR "/src/src/Gateway/FlexConMan.ApiGateway"
RUN dotnet build "FlexConMan.ApiGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "FlexConMan.ApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FlexConMan.ApiGateway.dll"]
