FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["tridy a objekty2/tridy a objekty2.csproj", "tridy a objekty2/"]
RUN dotnet restore "tridy a objekty2/tridy a objekty2.csproj"
COPY . .
WORKDIR "/src/tridy a objekty2"
RUN dotnet build "./tridy a objekty2.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./tridy a objekty2.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "tridy a objekty2.dll"]
