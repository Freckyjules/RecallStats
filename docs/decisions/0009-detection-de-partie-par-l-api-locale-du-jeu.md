# 0009. Détection de la partie par l'API locale du jeu, appelée par le back

- **Date** : 12/12/2026
- **Statut** : Remplacée par [0010](0010-detection-de-partie-par-l-application-electron.md)

## Contexte

US-2.1 détecte la partie en cours à son lancement, avec le champion joué, et US-2.2 a besoin du champion et du rôle des ennemis. L'[ADR 0001](0001-application-desktop-electron-angular-aspnet.md) prévoyait que l'accès au client LoL passe par Electron, qui n'existe pas encore.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Spectator-v5 (API web Riot) | marche depuis n'importe quelle machine | pas de rôles, consomme le quota de la clé, indisponible quand la clé expire |
| API du lanceur (LCU) | donne la file exacte et la sélection des champions | non documentée officiellement, demande de lire un fichier de session protégé par mot de passe |
| **Live Client Data API** (`https://127.0.0.1:2999`) | officielle, locale, sans clé ni quota, donne champions et positions | n'existe que pendant la partie, sur la machine qui joue ; ne distingue pas Solo/Duo, Flex et normale |

## Décision

- Le **back** interroge la Live Client Data API. Il tourne sur la machine du joueur, comme le jeu : **Electron n'est pas nécessaire** pour la détection. Il le restera pour l'overlay.
- Le front demande la situation au back toutes les 5 secondes et bascule d'écran au début et à la fin de la partie. La fin n'est annoncée qu'après 12 secondes sans réponse du jeu, pour ne pas réagir à une réponse manquée.
- Le jeu signe son API avec un certificat propre à Riot, inconnu de Windows : il est accepté **uniquement pour l'adresse locale** (`127.0.0.1`).
- Les noms français et les portraits des champions viennent de **Data Dragon**, gardés en mémoire ; s'il est indisponible, l'application affiche les identifiants, sans portrait.

## Conséquences

- Solo/Duo, Flex, normales et Swiftplay sont pris en charge de la même façon ; l'écran ne précise pas la file. Une partie personnalisée ou contre des bots est aussi détectée, car le jeu l'annonce comme une partie classique.
- Si le back est un jour hébergé ailleurs, la détection devra passer par Electron.
- Le jeu n'annonce pas le serveur : « Suivre ce compte » reprend le serveur du compte suivi jusque-là.
- La partie terminée n'est gardée qu'en mémoire : si l'application est fermée avant la fin, la proposition de note est perdue, mais la note peut s'écrire plus tard (US-3.1).
