# Use the .NET SDK image to build the application
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["Backend/CareConnect/CareConnect/CareConnect.csproj", "Backend/CareConnect/CareConnect/"]
RUN dotnet restore "Backend/CareConnect/CareConnect/CareConnect.csproj"

# Copy the rest of the application code
COPY . .

# Build and publish the application
WORKDIR "/src/Backend/CareConnect/CareConnect"
RUN dotnet build "CareConnect.csproj" -c Release -o /app/build
RUN dotnet publish "CareConnect.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the ASP.NET runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080

# Copy the published application from the build stage
COPY --from=build /app/publish .

# Set the entry point
ENTRYPOINT ["dotnet", "CareConnect.dll"]