# Image de l'API : une première étape compile avec le SDK .NET, la seconde ne garde
# que le runtime ASP.NET et l'application publiée (image finale légère, sans SDK).
# Le contexte de build est le dossier backend :
#   docker build -f src/RecallStats.Api/Dockerfile .

# --- Étape 1 : compilation, sur la machine qui construit, pour l'architecture visée (pas d'émulation) ---
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /source

# Les fichiers de projet d'abord : la restauration des paquets n'est refaite que si l'un d'eux change.
COPY src/RecallStats.Domain/RecallStats.Domain.csproj src/RecallStats.Domain/
COPY src/RecallStats.Application/RecallStats.Application.csproj src/RecallStats.Application/
COPY src/RecallStats.Infrastructure/RecallStats.Infrastructure.csproj src/RecallStats.Infrastructure/
COPY src/RecallStats.Api/RecallStats.Api.csproj src/RecallStats.Api/
RUN dotnet restore src/RecallStats.Api/RecallStats.Api.csproj -a $TARGETARCH

COPY src/ src/
RUN dotnet publish src/RecallStats.Api/RecallStats.Api.csproj -c Release -a $TARGETARCH --self-contained false --no-restore -o /app \
    && mkdir /data

# --- Étape 2 : exécution ---
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# La base SQLite vit dans /data, un volume : elle survit au remplacement du conteneur.
COPY --from=build --chown=app:app /data /data
VOLUME /data
ENV ConnectionStrings__RecallStats="Data Source=/data/recallstats.db"

# Sans droits root (utilisateur « app » de l'image), port 8080.
USER app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "RecallStats.Api.dll"]
