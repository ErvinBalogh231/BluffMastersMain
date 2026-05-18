# Use the official .NET 8 SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["BluffMasters.csproj", "./"]
RUN dotnet restore "BluffMasters.csproj"

# Copy everything else and build
COPY . .
RUN dotnet build "BluffMasters.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "BluffMasters.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage - runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Copy published app
COPY --from=publish /app/publish .

# Set environment variables
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "BluffMasters.dll"]