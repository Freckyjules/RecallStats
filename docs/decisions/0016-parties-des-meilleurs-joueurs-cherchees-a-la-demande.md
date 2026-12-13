# 0016. Parties des meilleurs joueurs cherchées à la demande

- **Date** : 13/12/2026
- **Statut** : Remplacée par l'[ADR 0017](0017-parties-des-meilleurs-joueurs-cherchees-sans-limite.md)

## Contexte

US-5.2 montre les objets des meilleurs joueurs sur le matchup demandé. Riot ne sait pas répondre à « donne-moi les parties de Mordekaiser contre Aatrox en Master et plus » : on ne peut lire que les parties d'un joueur, une par une.

Mesuré avec la clé du projet (100 appels toutes les 2 minutes, **comptés séparément pour chaque serveur et chaque région**) :

- EUW et KR ont chacun 11 000 joueurs Master et plus ;
- sur 130 parties de Challenger lues au hasard, aucune avec Mordekaiser au top ;
- un matchup courant représente environ 5 % des parties d'un spécialiste du champion.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Lire toutes les parties du haut du classement | tout est prêt d'avance | des centaines de milliers de parties à lire et à garder sur le Pi |
| Lire les pages d'un site de statistiques | rapide | pas d'API publique, dépend d'un site qui peut changer ou refuser |
| **Recenser les spécialistes, puis chercher à la demande** | peu de données, uniquement ce qui sert | recensement d'environ 4 heures la première fois, recherche progressive |

## Décision

Une tâche de fond de l'API (`TopPlayerWorker`) fait tourner deux choses, sur EUW et KR en parallèle :

- **Le recensement** : le classement Master et plus est relu chaque jour, et les 3 champions les plus joués de chaque joueur tous les 14 jours. Un champion délaissé depuis plus de 63 jours est ignoré.
- **La recherche** : elle part quand un écran demande un matchup, et continue 6 heures après la dernière demande. La dernière demande passe devant les autres. Elle s'arrête à 100 parties trouvées.

Pour trouver vite :

- on lit d'abord les joueurs qui ont **le plus de chances** d'avoir joué le champion, d'après leurs parties déjà lues (de 14 % à 64 % de parties utiles) ;
- la chronologie, qui donne les objets, n'est lue que pour les parties du matchup demandé ;
- les parties sont lues de la plus récente à la plus ancienne : la première hors des 3 derniers patchs arrête la lecture du joueur.

Les appels sont partagés (`RiotCallBudget`) : dans une région où joue un joueur suivi, la recherche n'utilise jamais plus de la moitié de la limite. Elle a aussi son propre client HTTP, pour qu'une panne de son côté ne bloque pas les écrans.

Les parties lues sont gardées dans `TopPlayerMatches`, tous adversaires confondus, et supprimées quand leur patch sort des 3 derniers.

## Conséquences

- Un matchup dont les parties sont déjà lues s'affiche en quelques secondes ; un matchup neuf se remplit en quelques minutes, plus lentement si le champion est rare.
- Tant que le premier recensement n'est pas fini, des spécialistes manquent : l'écran montre où il en est.
- Sur certains matchups rares, il peut n'y avoir aucune partie.
- L'ordre de lecture et les demandes sont en mémoire : après un redémarrage, la recherche reprend dès qu'un écran la redemande, sans relire les parties gardées.
- En développement, la tâche est coupée (`TopPlayers:IsEnabled`), car la clé Riot est la même que celle de l'API en ligne.
