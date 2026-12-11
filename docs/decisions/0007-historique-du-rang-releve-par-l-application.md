# 0007. Historique du rang relevé par l'application

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

US-1.4 trace l'évolution du rang, par partie ou par jour. Riot ne donne que le rang et les LP **du moment** (League-v4) ; les parties (Match-v5) n'indiquent pas les LP gagnés ou perdus. L'historique des LP n'existe donc nulle part chez Riot.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Sites tiers (op.gg, etc.) | historique ancien | pas d'API officielle, contraire au choix de n'utiliser que l'API Riot ([ADR 0001](0001-application-desktop-electron-angular-aspnet.md)) |
| Reconstituer les LP à partir des parties | historique dès la première partie lue | impossible : le gain de LP varie d'une partie à l'autre et n'est pas fourni |
| **Relever le rang à chaque mise à jour** | exact, simple, s'appuie sur la mise à jour existante | l'historique ne commence qu'au premier relevé |

## Décision

À chaque mise à jour des statistiques ([ADR 0006](0006-cache-local-des-parties-riot.md)), l'application enregistre un **relevé** (palier, division, LP, date) dans la base locale quand :

- c'est le premier relevé de la file ;
- le nombre de parties de la saison a changé : le relevé porte alors la dernière partie jouée (résultat et champion) ;
- le rang ou les LP ont changé sans partie (perte de LP par inactivité, par exemple).

La courbe est tracée à partir de ces relevés, sur une **échelle continue** : 100 points par division, 400 par palier, puis les LP s'ajoutent à partir de Master. Une montée de division reste ainsi au-dessus de la division précédente, et l'écart entre deux points donne le gain ou la perte de LP.

## Conséquences

- L'écran indique « Historique enregistré depuis le … » : rien n'est montré avant le premier relevé.
- Si plusieurs parties sont jouées pendant que l'application est fermée, un seul relevé est pris au lancement suivant, avec la dernière de ces parties.
- Avec la vérification toutes les 2 minutes, chaque partie jouée application ouverte a son relevé ; la détection de fin de partie par Electron (EPIC-02) rendra le relevé immédiat.
