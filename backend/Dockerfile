FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ProvaConnectSea.Api.csproj", "./"]
RUN dotnet restore "./ProvaConnectSea.Api.csproj"
COPY . .
WORKDIR "/src/"
RUN dotnet publish "ProvaConnectSea.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProvaConnectSea.Api.dll"]
