FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/FileAnalysis/FileAnalysis.Domain/FileAnalysis.Domain.csproj src/FileAnalysis/FileAnalysis.Domain/
COPY src/FileAnalysis/FileAnalysis.Application/FileAnalysis.Application.csproj src/FileAnalysis/FileAnalysis.Application/
COPY src/FileAnalysis/FileAnalysis.Infrastructure/FileAnalysis.Infrastructure.csproj src/FileAnalysis/FileAnalysis.Infrastructure/
COPY src/FileAnalysis/FileAnalysis.Api/FileAnalysis.Api.csproj src/FileAnalysis/FileAnalysis.Api/
RUN dotnet restore src/FileAnalysis/FileAnalysis.Api/FileAnalysis.Api.csproj

COPY src/FileAnalysis/ src/FileAnalysis/
RUN dotnet publish src/FileAnalysis/FileAnalysis.Api/FileAnalysis.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FileAnalysis.Api.dll"]
