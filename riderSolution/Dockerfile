# -------- BUILD --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY riderSolution.sln ./

COPY Vehicles.API/Vehicles.API.csproj Vehicles.API/
COPY Vehicles.Application/*.csproj Vehicles.Application/
COPY Vehicles.Domain/*.csproj Vehicles.Domain/
COPY Vehicles.Infrastructure/*.csproj Vehicles.Infrastructure/
COPY Vehicles.NotificationsWorker/*.csproj Vehicles.NotificationsWorker/

RUN dotnet restore Vehicles.API/Vehicles.API.csproj

COPY . .

RUN dotnet publish Vehicles.API/Vehicles.API.csproj -c Release -o /app/publish /p:UseAppHost=false

# -------- RUNTIME --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Vehicles.API.dll"]

