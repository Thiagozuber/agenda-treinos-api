FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY AgendaTreinos.sln ./
COPY src/AgendaTreinos.Api/AgendaTreinos.Api.csproj src/AgendaTreinos.Api/
COPY tests/AgendaTreinos.Tests/AgendaTreinos.Tests.csproj tests/AgendaTreinos.Tests/
RUN dotnet restore src/AgendaTreinos.Api/AgendaTreinos.Api.csproj
COPY src/ src/
RUN dotnet publish src/AgendaTreinos.Api/AgendaTreinos.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AgendaTreinos.Api.dll"]
