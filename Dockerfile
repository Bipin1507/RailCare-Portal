# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:11.0-preview AS build
WORKDIR /src
COPY ["RailCare.Web/RailCare.Web.csproj", "RailCare.Web/"]
RUN dotnet restore "RailCare.Web/RailCare.Web.csproj"
COPY . .
WORKDIR "/src/RailCare.Web"
RUN dotnet build "RailCare.Web.csproj" -c Release -o /app/build
RUN dotnet publish "RailCare.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:11.0-preview AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RailCare.Web.dll"]
