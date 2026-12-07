FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OutboxExample.WebAPI/OutboxExample.WebAPI.csproj", "OutboxExample.WebAPI/"]
COPY ["OutboxExample.Infrastructure/OutboxExample.Infrastructure.csproj", "OutboxExample.Infrastructure/"]
RUN dotnet restore "OutboxExample.WebAPI/OutboxExample.WebAPI.csproj"
COPY . .
WORKDIR "/src/OutboxExample.WebAPI"
RUN dotnet build "./OutboxExample.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OutboxExample.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OutboxExample.WebAPI.dll"]
