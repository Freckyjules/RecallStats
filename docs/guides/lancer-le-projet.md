# Lancer le projet

## Prérequis

- **.NET 10** (SDK 10.0)
- **Node.js 24** ou plus récent : Angular 22 refuse les versions de Node inférieures à 22.22.
- Une **clé d'API Riot**, à créer sur [developer.riotgames.com](https://developer.riotgames.com/).

## Clé d'API Riot

La clé reste côté back : elle ne va **jamais** dans un fichier versionné, ni dans le front (elle y serait lisible par n'importe qui). En développement, elle est rangée dans les *user secrets* du projet Api, stockés hors du dépôt :

```powershell
dotnet user-secrets set "Riot:ApiKey" "RGAPI-…" --project backend/src/RecallStats.Api
```

Une clé de développement **expire au bout de 24 h**. Quand elle a expiré, l'application affiche « Service Riot indisponible, réessayez dans quelques instants » et l'API journalise « Riot a répondu 401 » : il suffit d'en générer une nouvelle et de relancer la commande ci-dessus.

Sans clé, l'API refuse de démarrer et explique quoi faire.

## Lancer

Deux terminaux, depuis la racine du dépôt :

```powershell
dotnet run --project backend/src/RecallStats.Api --launch-profile http
```

```powershell
npm --prefix frontend start
```

Puis ouvrir http://localhost:4200. Le front redirige les appels `/api/…` vers l'API (`frontend/proxy.conf.json`).

### Les objets des meilleurs joueurs

La recherche des parties des meilleurs joueurs est coupée en développement : elle utilise beaucoup d'appels, et la clé Riot est la même que celle de l'API en ligne ([ADR 0016](../decisions/0016-parties-des-meilleurs-joueurs-cherchees-a-la-demande.md)). Pour l'essayer, la ligne de commande suivante lance l'API avec la recherche active :

```powershell
$env:TopPlayers__IsEnabled = "true"; dotnet run --project backend/src/RecallStats.Api --launch-profile http
```

### L'application PC

Pour que RecallStats reconnaisse la partie, il faut l'application Electron, sur le PC où l'on joue ([ADR 0010](../decisions/0010-detection-de-partie-par-l-application-electron.md)). Dans un navigateur, tout fonctionne sauf la détection.

Une seule fois :

```powershell
npm --prefix desktop install
```

Puis, l'API et le front étant lancés :

```powershell
npm --prefix desktop start
```

Le premier lancement télécharge Electron. La variable d'environnement `RECALLSTATS_URL` change l'adresse du front (`http://localhost:4200` par défaut).

L'application **installée** ne demande rien de tout cela : elle contient le front et utilise l'API hébergée. Voir [Publier l'application PC](publier-l-application-pc.md).

La base SQLite `recallstats.db` est créée au premier lancement, à côté de l'API ([ADR 0005](../decisions/0005-base-locale-sqlite.md)). La supprimer remet l'application à zéro.

## Tests

```powershell
dotnet test backend/RecallStats.slnx
```

```powershell
npm --prefix frontend test -- --watch=false
```

```powershell
npm --prefix desktop test
```

Les tests d'acceptation (`RecallStats.AcceptanceTests`) jouent les scénarios Gherkin de `docs/features/` sur l'API, avec un faux Riot : ils ne demandent ni clé ni réseau.
