FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CatCMS.ContentService.API/CatCMS.ContentService.API.csproj", "CatCMS.ContentService.API/"]
COPY ["CatCMS.ContentService.Application/CatCMS.ContentService.Application.csproj", "CatCMS.ContentService.Application/"]
COPY ["CatCMS.ContentService.Domain/CatCMS.ContentService.Domain.csproj", "CatCMS.ContentService.Domain/"]
COPY ["CatCMS.ContentService.Infrastructure/CatCMS.ContentService.Infrastructure.csproj", "CatCMS.ContentService.Infrastructure/"]

RUN dotnet restore "CatCMS.ContentService.API/CatCMS.ContentService.API.csproj"

COPY . .

WORKDIR "/src/CatCMS.ContentService.API"
RUN dotnet build "CatCMS.ContentService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CatCMS.ContentService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CatCMS.ContentService.API.dll"]