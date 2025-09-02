# Use the official .NET 8.0 runtime as the base image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Use the official .NET 8.0 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MasterAdminERP.API.csproj", "."]
RUN dotnet restore "MasterAdminERP.API.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "MasterAdminERP.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MasterAdminERP.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MasterAdminERP.API.dll"]
