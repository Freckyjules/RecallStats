# 0010. Détection de la partie par l'application Electron

- **Date** : 12/12/2026
- **Statut** : Acceptée
- **Remplace** : [ADR 0009](0009-detection-de-partie-par-l-api-locale-du-jeu.md)

## Contexte

L'[ADR 0009](0009-detection-de-partie-par-l-api-locale-du-jeu.md) faisait lire le jeu par le back, parce qu'il tournait sur la machine du joueur. Le back sera à terme **hébergé ailleurs** : il ne pourra plus joindre `https://127.0.0.1:2999`, qui n'existe que sur le PC où l'on joue.

Une page web ne peut pas lire le jeu elle-même : le navigateur refuse son certificat, inconnu de Windows, et le jeu n'autorise pas les appels venus d'un site.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Spectator-v5 (API web Riot) | aucun programme sur le PC | pas de rôles, consomme le quota de la clé |
| Petit programme en arrière-plan, sans fenêtre | léger | un programme de plus à installer, ne prépare pas l'affichage par-dessus le jeu |
| **Application Electron** | prévue par l'[ADR 0001](0001-application-desktop-electron-angular-aspnet.md), même front, prépare l'installation et l'overlay | plus lourde (Chromium embarqué) |

## Décision

- **Electron lit la Live Client Data API** (`desktop/src/live-client.ts`) et la traduit : identifiant stable du champion, rôle, équipe.
- Le **front** demande la partie à Electron toutes les 5 secondes par un pont minimal, `window.recallStats.readGame()`, puis l'**envoie à l'API** (`POST /api/live-game/observation`). Sans pont (simple navigateur) ou sans partie, il lit seulement la situation connue (`GET /api/live-game`).
- Le **back** ne lit plus rien sur la machine. Il garde le reste : compte suivi, modes pris en charge, matchup, notes, fin de partie après 12 secondes sans nouvelles.
- **Electron ouvre le front par son adresse** (`RECALLSTATS_URL`, `http://localhost:4200` par défaut) au lieu de l'embarquer : le front et l'API restent sur la même origine, sans CORS à configurer.
- La fenêtre est isolée (`contextIsolation`, `sandbox`, pas de Node dans la page). Le pont ne répond qu'à l'origine de RecallStats, et les autres sites s'ouvrent dans le navigateur.
- Le certificat du jeu n'est accepté que pour `127.0.0.1`, comme avant.
- Seul le Riot ID du joueur est envoyé à l'API ; celui des autres joueurs **ne quitte pas le PC**.

## Conséquences

- La détection demande l'application ouverte sur le PC où l'on joue. Dans un navigateur seul, le reste de RecallStats fonctionne, et l'écran « Partie en cours » l'explique.
- Une partie reconnue est visible dans un navigateur ouvert ailleurs, tant que l'application PC est ouverte.
- L'API croit ce que l'application lui envoie. C'est sans conséquence sur les statistiques, qui viennent toujours de Riot.
- **Avant d'héberger le back**, il faudra une décision sur la connexion : l'API n'a aujourd'hui aucune authentification et ne suit qu'un seul compte, partagé par tous ceux qui l'appellent.
- Les limites de l'ADR 0009 sur la file, le serveur et la note perdue au redémarrage du back restent valables.
