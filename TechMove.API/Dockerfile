FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TechMove.API/TechMove.API.csproj", "TechMove.API/"]
COPY ["TechMove.Shared/TechMove.Shared.csproj", "TechMove.Shared/"]
RUN dotnet restore "TechMove.API/TechMove.API.csproj"
COPY . .
WORKDIR "/src/TechMove.API"
RUN dotnet build "TechMove.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TechMove.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TechMove.API.dll"]