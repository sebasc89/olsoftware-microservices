FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["Gateway.API/Gateway.API.csproj", "Gateway.API/"]

# Restore dependencies
RUN dotnet restore "Gateway.API/Gateway.API.csproj"

# Copy everything else
COPY . .

# Build
WORKDIR "/src/Gateway.API"
RUN dotnet build "Gateway.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Gateway.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY ["Gateway.API/ocelot.json", "."]
ENTRYPOINT ["dotnet", "Gateway.API.dll"]