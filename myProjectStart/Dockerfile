FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY . .

RUN dotnet restore myProjectStartCore/myProjectStartCore.csproj
RUN dotnet publish myProjectStartCore/myProjectStartCore.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app

COPY --from=build /app/out .

RUN mkdir -p /app/AppData
COPY myProjectStartCore/AppData/autec.db /app/AppData/autec.db

ENV ASPNETCORE_URLS=http://+:5063
ENV ASPNETCORE_ENVIRONMENT=Development

EXPOSE 5063

CMD ["dotnet", "myProjectStartCore.dll"]
