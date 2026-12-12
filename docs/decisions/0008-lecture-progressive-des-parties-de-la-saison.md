# 0008. Lecture progressive des parties de la saison

- **Date** : 12/12/2026
- **Statut** : Acceptée

## Contexte

Les stats par rôle (US-1.3) et l'historique d'un matchup (US-2.2) demandent le détail de **chaque partie de la saison** : le rôle joué, le champion et l'adversaire de lane ne sont que dans Match-v5, à raison d'un appel par partie. Pour une saison de 800 parties, avec la limite de 100 appels toutes les 2 minutes d'une clé de développement, la première lecture prend une vingtaine de minutes : impossible de faire attendre l'écran.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Tout lire avant d'afficher | simple | écran bloqué vingt minutes |
| Service de fond dans l'API | indépendant de l'écran | tourne même sans personne devant, difficile à tester et à rythmer avec les autres appels |
| **Paquets demandés par l'écran** | l'écran s'affiche tout de suite et se complète, rythme maîtrisé, testable appel par appel | la lecture n'avance que quand l'application est ouverte |

## Décision

- `POST /api/match-sync` lit un **paquet de 12 parties** encore inconnues, des plus récentes aux plus anciennes (Solo/Duo, puis Flex, puis Normale), et renvoie l'avancement. Le front le rappelle toutes les 20 secondes tant qu'il en reste, puis toutes les 2 minutes pour trouver les nouvelles parties.
- Les parties gardées en local ([ADR 0006](0006-cache-local-des-parties-riot.md)) couvrent désormais **toutes les files prises en charge** et portent le rôle réellement joué (`teamPosition`, après les échanges) et le champion ennemi du même rôle. L'ancien cache est vidé par la migration : il se relit chez Riot.
- Les stats par rôle et les historiques sont calculés **uniquement sur les parties locales** : ils n'interrogent jamais Riot.
- Riot ne fournit pas la date de début de saison : elle est dans la configuration (`Season:Start`) et **doit être mise à jour à chaque nouvelle saison**.

## Conséquences

- Au premier lancement, les chiffres par rôle grandissent pendant quelques minutes ; l'écran affiche « Lecture des parties de la saison : 320 / 781 ».
- **Riot ne liste pas toujours toutes les parties de la saison.** Constaté le 12/12/2026 : 731 parties Solo/Duo listées pour 768 comptées par le classement, la plus ancienne datant du 18/02/2026. Le total par rôle peut donc être inférieur au bilan de la saison, qui vient de League-v4.
- Les normales regroupent les files 400, 430, 480 et 490 de Riot.
