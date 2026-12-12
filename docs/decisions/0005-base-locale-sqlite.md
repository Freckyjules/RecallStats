# 0005. Base de données locale SQLite avec EF Core

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

L'application doit retenir des données d'un lancement à l'autre : d'abord le compte suivi (US-1.1), plus tard les notes de matchup et l'historique du rang. RecallStats est une application desktop pour un seul joueur : le back tourne sur la machine du joueur, sans serveur distant ([ADR 0001](0001-application-desktop-electron-angular-aspnet.md)).

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Fichier JSON | aucun paquet, lisible à la main | pas de requêtes, tout à réécrire quand les notes et l'historique arrivent |
| **SQLite + EF Core** | un seul fichier, rien à installer, requêtes et migrations | une dépendance de plus |
| SQL Server / PostgreSQL | puissant | un serveur à installer sur la machine du joueur, disproportionné |

## Décision

Les données sont stockées dans une base **SQLite** locale, accédée par **EF Core** depuis la couche Infrastructure. Le schéma évolue par migrations nommées (`InitialCreate`, …), appliquées automatiquement au démarrage de l'API.

## Conséquences

- La chaîne de connexion est dans `appsettings.json` (`ConnectionStrings:RecallStats`) ; en développement, le fichier `recallstats.db` est créé à côté de l'API et ignoré par Git.
- Les tests d'acceptation lancent l'API sur un fichier SQLite temporaire : relancer l'application revient à relancer l'API sur le même fichier.
- Quand l'application sera empaquetée avec Electron, la base devra aller dans le dossier de données de l'utilisateur, pas dans le dossier d'installation.
- Le projet reste en .NET 10 (LTS) : les paquets EF Core sont fixés en version 10.
