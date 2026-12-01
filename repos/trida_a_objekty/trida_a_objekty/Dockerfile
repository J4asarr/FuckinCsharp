FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["trida_a_objekty/trida_a_objekty.csproj", "trida_a_objekty/"]
RUN dotnet restore "trida_a_objekty/trida_a_objekty.csproj"
COPY . .
WORKDIR "/src/trida_a_objekty"
RUN dotnet build "./trida_a_objekty.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./trida_a_objekty.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "trida_a_objekty.dll"]
