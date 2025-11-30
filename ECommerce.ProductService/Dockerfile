# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln .
COPY ECommerce.ProductService/ECommerce.ProductService.csproj ECommerce.ProductService/
RUN dotnet restore "ECommerce.ProductService/ECommerce.ProductService.csproj"

COPY . .
WORKDIR "/app/ECommerce.ProductService"
RUN dotnet build "ECommerce.ProductService.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ECommerce.ProductService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.ProductService.dll"]