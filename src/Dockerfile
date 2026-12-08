FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /Yaub
COPY . .

RUN dotnet restore

RUN dotnet build -c Release -o ./build

FROM mcr.microsoft.com/dotnet/runtime:10.0

COPY --from=build /Yaub/build /app
LABEL org.opencontainers.image.source=https://github.com/Sajidur78/YAUB
LABEL org.opencontainers.image.description="Yet Another Utility Bot for Discord"
CMD ["dotnet", "/app/Yaub.dll"]