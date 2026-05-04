FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY StickerPrintMvp.csproj .
RUN dotnet restore StickerPrintMvp.csproj

COPY . .
RUN dotnet publish StickerPrintMvp.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:${PORT}
EXPOSE 10000

ENTRYPOINT ["dotnet", "StickerPrintMvp.dll"]