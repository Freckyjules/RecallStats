# 0001. Application desktop Electron + Angular, back ASP.NET Core

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

RecallStats doit :

- afficher les statistiques du joueur à partir de l'API officielle de Riot ;
- détecter la partie en cours et afficher des informations **pendant la partie**, sur un second écran ou par-dessus le jeu ;
- garder des notes personnelles par matchup.

Contraintes :

- la clé de l'API Riot doit rester secrète et l'API Riot refuse les appels directs depuis un navigateur ;
- l'historique du rang n'est pas fourni par Riot : il faut l'enregistrer soi-même ;
- un affichage par-dessus le jeu et l'accès au client LoL local sont impossibles depuis un site web.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Site web seul | simple à déployer | pas d'overlay, pas d'accès au client LoL local |
| **Electron + Angular** | overlay possible, accès local, même front utilisable en navigateur, beaucoup d'exemples d'overlays de jeu | application plus lourde (Chromium embarqué) |
| Tauri + Angular | application légère | partie native en Rust, moins d'exemples pour LoL |
| WPF / Avalonia (C# pur) | un seul langage | overlay et graphiques plus pénibles à faire |

## Décision

- **Front** : Angular, indépendant d'Electron (utilisable seul dans un navigateur pour développer).
- **Desktop** : Electron, qui embarque le front Angular et gère la fenêtre, l'overlay et l'accès au client LoL.
- **Back** : API ASP.NET Core, qui détient la clé Riot, appelle l'API Riot et enregistre l'historique et les notes.

Le dépôt est découpé en `frontend/`, `desktop/` et `backend/`.

## Conséquences

- Trois parties à faire tourner ensemble en développement.
- L'application pèse plus lourd en mémoire qu'une application native (comme Discord).
- La clé Riot reste côté back ; une application partagée à d'autres demandera d'héberger le back.
- La clé de développement Riot expire toutes les 24 h : une clé permanente devra être demandée à Riot.
