FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/FileStoring/FileStoring.Domain/FileStoring.Domain.csproj src/FileStoring/FileStoring.Domain/
COPY src/FileStoring/FileStoring.Application/FileStoring.Application.csproj src/FileStoring/FileStoring.Application/
COPY src/FileStoring/FileStoring.Infrastructure/FileStoring.Infrastructure.csproj src/FileStoring/FileStoring.Infrastructure/
COPY src/FileStoring/FileStoring.Api/FileStoring.Api.csproj src/FileStoring/FileStoring.Api/
RUN dotnet restore src/FileStoring/FileStoring.Api/FileStoring.Api.csproj

COPY src/FileStoring/ src/FileStoring/
RUN dotnet publish src/FileStoring/FileStoring.Api/FileStoring.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

RUN mkdir -p /data/artifacts && chown "$APP_UID" /data/artifacts

COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FileStoring.Api.dll"]
