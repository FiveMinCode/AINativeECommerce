# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln .
COPY ECommerce.DiscountService/ECommerce.DiscountService.csproj ECommerce.DiscountService/
RUN dotnet restore "ECommerce.DiscountService/ECommerce.DiscountService.csproj"

COPY . .
WORKDIR "/app/ECommerce.DiscountService"
RUN dotnet build "ECommerce.DiscountService.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ECommerce.DiscountService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.DiscountService.dll"]