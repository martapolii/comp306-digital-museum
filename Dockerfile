FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY DigitalMuseum.Api/DigitalMuseum.Api.csproj DigitalMuseum.Api/
COPY DigitalMuseum.Data/DigitalMuseum.Data.csproj DigitalMuseum.Data/
RUN dotnet restore DigitalMuseum.Api/DigitalMuseum.Api.csproj

COPY DigitalMuseum.Api/ DigitalMuseum.Api/
COPY DigitalMuseum.Data/ DigitalMuseum.Data/
RUN dotnet publish DigitalMuseum.Api/DigitalMuseum.Api.csproj \
    --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "DigitalMuseum.Api.dll"]
