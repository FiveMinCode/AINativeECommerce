# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln .
COPY ECommerce.NotificationService/ECommerce.NotificationService.csproj ECommerce.NotificationService/
RUN dotnet restore "ECommerce.NotificationService/ECommerce.NotificationService.csproj"

COPY . .
WORKDIR "/app/ECommerce.NotificationService"
RUN dotnet build "ECommerce.NotificationService.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ECommerce.NotificationService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.NotificationService.dll"]