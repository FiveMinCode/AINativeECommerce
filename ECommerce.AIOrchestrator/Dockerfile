# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln .
COPY ECommerce.AIOrchestrator/ECommerce.AIOrchestrator.csproj ECommerce.AIOrchestrator/
RUN dotnet restore "ECommerce.AIOrchestrator/ECommerce.AIOrchestrator.csproj"

COPY . .
WORKDIR "/app/ECommerce.AIOrchestrator"
RUN dotnet build "ECommerce.AIOrchestrator.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ECommerce.AIOrchestrator.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.AIOrchestrator.dll"]