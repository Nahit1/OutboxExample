FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OutboxExample.Worker/OutboxExample.Worker.csproj", "OutboxExample.Worker/"]
COPY ["OutboxExample.Infrastructure/OutboxExample.Infrastructure.csproj", "OutboxExample.Infrastructure/"]
RUN dotnet restore "OutboxExample.Worker/OutboxExample.Worker.csproj"
COPY . .
WORKDIR "/src/OutboxExample.Worker"
RUN dotnet publish "./OutboxExample.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OutboxExample.Worker.dll"]
