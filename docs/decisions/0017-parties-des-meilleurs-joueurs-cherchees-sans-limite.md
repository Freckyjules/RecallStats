# 0017. Parties des meilleurs joueurs cherchées sans limite, à partir de Diamant I

- **Date** : 14/12/2026
- **Statut** : Acceptée, remplace l'[ADR 0016](0016-parties-des-meilleurs-joueurs-cherchees-a-la-demande.md)

## Contexte

Une fois le recensement Master et plus terminé, Mordekaiser contre Darius n'avait que 76 parties, sur plus de 10 000 parties lues. Seules 38 allaient jusqu'au troisième objet : l'enchaînement le plus joué ne comptait que 3 parties, ce qui ne veut rien dire.

Le manque ne venait pas de la limite de 100 parties, mais du nombre de joueurs. Mesuré avec la clé du projet :

- 116 spécialistes de Mordekaiser parmi les 22 000 joueurs recensés ;
- environ 23 400 joueurs Diamant I sur chaque serveur, donnés par pages de 205 ;
- Riot ne donne que les 10 000 premiers Masters de chaque serveur : en EUW, ceux sous 499 LP sont introuvables, y compris avec `league-exp-v4`.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Augmenter seulement la limite de parties | aucun appel de plus pour le recensement | ne change rien : presque toutes les parties étaient déjà lues |
| Ajouter le serveur NA | même niveau, quota d'appels séparé | moins de joueurs que le Diamant I |
| **Descendre à Diamant I, sans limite de parties** | environ trois fois plus de joueurs | niveau un peu plus bas, recensement d'une dizaine d'heures la première fois |

## Décision

Ce qui ne change pas : une tâche de fond recense les spécialistes d'EUW et de KR (un des 3 champions les plus joués), lit leurs parties Solo/Duo des 3 derniers patchs en commençant par les joueurs les plus prometteurs, et garde tout dans `TopPlayerMatches`. Dans une région où joue un joueur suivi, elle n'utilise jamais plus de la moitié de la limite de Riot.

Ce qui change :

- **Diamant I et plus.** Le classement demande environ 120 appels par serveur, plus que la limite. Il est lu une page à la fois, une fois par jour, et ne remplace l'ancien qu'une fois complet.
- **Aucune limite de parties** : la recherche lit tout ce qui existe.
- **Recherche continue** : les matchups demandés sont enregistrés dans `TopPlayerSearches` et reprennent après un redémarrage. Un matchup que personne n'a ouvert depuis 30 jours n'est plus cherché.
- **Priorités** : le matchup affiché à l'écran d'abord, puis ceux qui ont le moins de parties. 30 % des appels restent réservés au matchup affiché.
- **Fiabilité** : l'API donne le nombre de parties de chaque choix, et signale ceux qui en ont moins de 10.

## Conséquences

- Le nombre de parties augmente pendant des jours, sans que l'application soit ouverte.
- L'API lit presque en permanence, jusqu'à ce que tout soit lu. Les listes de parties des joueurs sont ensuite revues une fois par jour, ou toutes les 6 heures pour un matchup affiché.
- Un matchup rare peut toujours avoir peu de parties. Ajouter NA reste possible : il suffit de l'ajouter à `TopPlayerRules.Regions`.
- Les listes de parties à lire sont en mémoire : après un redémarrage, elles sont redemandées à Riot, sans relire les parties déjà gardées.
- En développement, la tâche est coupée (`TopPlayers:IsEnabled`), car la clé Riot est la même que celle de l'API en ligne.
