FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TechMove.Web/TechMove.Web.csproj", "TechMove.Web/"]
COPY ["TechMove.Shared/TechMove.Shared.csproj", "TechMove.Shared/"]
RUN dotnet restore "TechMove.Web/TechMove.Web.csproj"
COPY . .
WORKDIR "/src/TechMove.Web"
RUN dotnet build "TechMove.Web.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TechMove.Web.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TechMove.Web.dll"]