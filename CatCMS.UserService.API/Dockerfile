FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CatCMS.UserService.API/CatCMS.UserService.API.csproj", "CatCMS.UserService.API/"]
COPY ["CatCMS.UserService.Application/CatCMS.UserService.Application.csproj", "CatCMS.UserService.Application/"]
COPY ["CatCMS.UserService.Domain/CatCMS.UserService.Domain.csproj", "CatCMS.UserService.Domain/"]
COPY ["CatCMS.UserService.Infrastructure/CatCMS.UserService.Infrastructure.csproj", "CatCMS.UserService.Infrastructure/"]

RUN dotnet restore "CatCMS.UserService.API/CatCMS.UserService.API.csproj"

COPY . .

WORKDIR "/src/CatCMS.UserService.API"
RUN dotnet build "CatCMS.UserService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CatCMS.UserService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CatCMS.UserService.API.dll"]