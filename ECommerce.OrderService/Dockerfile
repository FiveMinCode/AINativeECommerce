# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln .
COPY ECommerce.OrderService/ECommerce.OrderService.csproj ECommerce.OrderService/
RUN dotnet restore "ECommerce.OrderService/ECommerce.OrderService.csproj"

COPY . .
WORKDIR "/app/ECommerce.OrderService"
RUN dotnet build "ECommerce.OrderService.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ECommerce.OrderService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.OrderService.dll"]