FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY MilesCarRental.sln .
COPY MilesCarRental.Domain/MilesCarRental.Domain.csproj             MilesCarRental.Domain/
COPY MilesCarRental.Application/MilesCarRental.Application.csproj   MilesCarRental.Application/
COPY MilesCarRental.Infraestructure/MilesCarRental.Infraestructure.csproj MilesCarRental.Infraestructure/
COPY MilesCarRental.API/MilesCarRental.API.csproj                   MilesCarRental.API/
RUN dotnet restore
COPY . .
RUN dotnet publish MilesCarRental.API/MilesCarRental.API.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development
ENTRYPOINT ["dotnet", "MilesCarRental.API.dll"]