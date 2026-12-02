FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Lab11-Zarate-Frodo.sln ./
COPY Lab11-Zarate-Frodo.Api/*.csproj Lab11-Zarate-Frodo.Api/
COPY Lab11-Zarate-Frodo.Application/*.csproj Lab11-Zarate-Frodo.Application/
COPY Lab11-Zarate-Frodo.Domain/*.csproj Lab11-Zarate-Frodo.Domain/
COPY Lab11-Zarate-Frodo.Infrastructure/*.csproj Lab11-Zarate-Frodo.Infrastructure/
RUN dotnet restore Lab11-Zarate-Frodo.sln

COPY . .
RUN dotnet publish Lab11-Zarate-Frodo.Api/Lab11-Zarate-Frodo.Api.csproj -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "Lab11-Zarate-Frodo.Api.dll"]
