FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Net_Netwise.csproj .

COPY . .
RUN dotnet publish "Net_Netwise.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
RUN mkdir -p /app/App_Data/Facts
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Net_Netwise.dll"]