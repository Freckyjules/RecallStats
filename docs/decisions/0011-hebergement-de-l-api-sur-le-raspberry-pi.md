# 0011. Hébergement de l'API sur le Raspberry Pi

- **Date** : 12/12/2026
- **Statut** : Acceptée

## Contexte

L'API tourne aujourd'hui sur le PC du joueur, à démarrer à la main. Elle doit être disponible en permanence, sur le Raspberry Pi (`Pi4Jules`, ARM 64 bits) qui héberge déjà Tradia avec Docker, Portainer et un tunnel Cloudflare.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| API installée avec l'application, sur le PC | rien à héberger | clé Riot à mettre sur chaque PC, données enfermées sur une machine |
| Service Linux installé à la main sur le Pi | pas de Docker | mise à jour manuelle, différent de Tradia |
| **Image Docker, GHCR et Portainer** | même chaîne que Tradia, mise à jour automatique, retour en arrière par image | un compte d'accès GHCR à donner à Portainer, car le dépôt est privé |

## Décision

- À chaque livraison sur `main`, GitHub Actions construit l'image `linux/arm64`, la publie sur `ghcr.io/freckyjules/recallstats-api` et appelle le webhook Portainer, qui redéploie.
- La compilation se fait sur la machine qui construit, pour l'architecture visée : ni émulation, ni machine ARM nécessaires.
- La base SQLite ([ADR 0005](0005-base-locale-sqlite.md)) vit dans un volume Docker.
- La clé Riot est une variable de la stack Portainer, jamais dans l'image ni dans le dépôt.
- **Le front n'est pas hébergé** : il sera livré dans l'installeur de l'application PC. Aujourd'hui, l'application l'ouvre par son adresse ([ADR 0010](0010-detection-de-partie-par-l-application-electron.md)) : ce point sera revu avec US-4.2.
- L'API est exposée par le tunnel Cloudflare sur `https://recallstats-api.tradia.tech` ; sur le Pi, elle n'écoute qu'en local (`127.0.0.1:8082`).
- **Elle est en accès libre, sans compte ni mot de passe** : choix assumé tant que RecallStats reste un projet personnel sans système de compte.

## Conséquences

- Un Pi ou une connexion en panne rend RecallStats indisponible.
- Qui connaît l'adresse peut lire, modifier et effacer les notes, et changer le compte suivi. L'API ne suit qu'un seul compte, commun à tous.
- La clé Riot de développement expire toutes les 24 h : un hébergement permanent demande une **clé personnelle** auprès de Riot.
- Ouvrir RecallStats à d'autres joueurs demandera un système de compte, donc un nouvel ADR.
- Hébergée, l'API ne peut plus lire le jeu elle-même : la détection de la partie passe à l'application PC (US-4.1).
