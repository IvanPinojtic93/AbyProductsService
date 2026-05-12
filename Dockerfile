FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["src/ProductsService.API/ProductsService.API.csproj",                         "src/ProductsService.API/"]
COPY ["src/ProductsService.Application/ProductsService.Application.csproj",         "src/ProductsService.Application/"]
COPY ["src/ProductsService.Domain/ProductsService.Domain.csproj",                   "src/ProductsService.Domain/"]
COPY ["src/ProductsService.Infrastructure/ProductsService.Infrastructure.csproj",   "src/ProductsService.Infrastructure/"]
RUN dotnet restore "src/ProductsService.API/ProductsService.API.csproj"
COPY . .
RUN dotnet build "src/ProductsService.API/ProductsService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/ProductsService.API/ProductsService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductsService.API.dll"]