FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props AgroTrace.slnx ./
COPY src/ src/
COPY tests/ tests/

RUN dotnet restore AgroTrace.slnx
RUN dotnet publish src/AgroTrace.Api/AgroTrace.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "AgroTrace.Api.dll"]
