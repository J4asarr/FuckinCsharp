FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Cernej_dzek/Cernej_dzek.csproj", "Cernej_dzek/"]
RUN dotnet restore "Cernej_dzek/Cernej_dzek.csproj"
COPY . .
WORKDIR "/src/Cernej_dzek"
RUN dotnet build "./Cernej_dzek.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Cernej_dzek.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cernej_dzek.dll"]
