# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Veritas.Api/Veritas.Api.csproj", "src/Veritas.Api/"]
COPY ["src/Veritas.Application/Veritas.Application.csproj", "src/Veritas.Application/"]
COPY ["src/Veritas.Domain/Veritas.Domain.csproj", "src/Veritas.Domain/"]
COPY ["src/Veritas.Infrastructure/Veritas.Infrastructure.csproj", "src/Veritas.Infrastructure/"]
RUN dotnet restore "./src/Veritas.Api/Veritas.Api.csproj"
COPY ["src/", "src/"]
WORKDIR "/src/src/Veritas.Api"
RUN dotnet build "./Veritas.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build -p:EnableSourceControlManagerQueries=false

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Veritas.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false -p:EnableSourceControlManagerQueries=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Veritas.Api.dll"]
