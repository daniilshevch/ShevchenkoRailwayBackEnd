# syntax=docker/dockerfile:1
# Build context: корінь репозиторію ShevchenkoRailwayBackEnd

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Спочатку лише csproj-файли, щоб шар з restore кешувався між збірками
COPY RailwayCore/RailwayCore/RailwayCore.csproj RailwayCore/RailwayCore/
COPY RailwayManagementSystemAPI/RailwayManagementSystemAPI/RailwayManagementSystemAPI.csproj RailwayManagementSystemAPI/RailwayManagementSystemAPI/
RUN dotnet restore RailwayManagementSystemAPI/RailwayManagementSystemAPI/RailwayManagementSystemAPI.csproj

COPY RailwayCore/ RailwayCore/
COPY RailwayManagementSystemAPI/ RailwayManagementSystemAPI/
RUN dotnet publish RailwayManagementSystemAPI/RailwayManagementSystemAPI/RailwayManagementSystemAPI.csproj \
    -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime

# QuestPDF (SkiaSharp) шукає шрифти через fontconfig. Verdana в Linux немає,
# тому ставимо DejaVu Sans (є кирилиця) і підставляємо його замість Verdana.
RUN apt-get update \
    && apt-get install -y --no-install-recommends fontconfig fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*
COPY docker/fonts/verdana-alias.conf /etc/fonts/conf.d/30-verdana-alias.conf

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

USER $APP_UID
ENTRYPOINT ["dotnet", "RailwayManagementSystemAPI.dll"]
