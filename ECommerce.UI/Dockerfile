# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all projects and restore
COPY *.sln .
COPY ECommerce.UI/ECommerce.UI.csproj ECommerce.UI/
RUN dotnet restore "ECommerce.UI/ECommerce.UI.csproj"

# Copy all source code
COPY . .
WORKDIR "/src/ECommerce.UI"
RUN dotnet build "ECommerce.UI.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ECommerce.UI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Final
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ECommerce.UI.dll"]