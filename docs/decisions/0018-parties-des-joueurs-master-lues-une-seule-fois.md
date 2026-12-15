# 0018. Toutes les parties des joueurs Master et plus, lues une seule fois

- **Date** : 15/12/2026
- **Statut** : Acceptée, complète l'[ADR 0017](0017-parties-des-meilleurs-joueurs-cherchees-sans-limite.md), part des appels remplacée par l'[ADR 0019](0019-lecture-master-a-parts-egales.md)

## Contexte

Avec les spécialistes seuls, Mordekaiser contre Darius plafonnait à 221 parties, alors que la recherche avait déjà lu 433 des 438 spécialistes de Mordekaiser. Il manquait les parties des très bons joueurs qui ne sont pas spécialistes du champion.

Mesuré le 15/12/2026 sur la base du Pi :

- 11 000 joueurs Master et plus sur EUW, autant sur KR (Riot ne donne pas les Masters au-delà des 10 000 premiers) ;
- un joueur fait en moyenne 48 parties Solo/Duo sur 3 patchs (médiane 23) ;
- une partie Master compte souvent plusieurs joueurs Master : il y a environ 100 000 parties différentes par serveur sur 3 patchs.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Lire aussi le joueur d'en face dans les parties des spécialistes | presque gratuit | gain faible : quelques dizaines de parties par matchup |
| Toutes les parties des joueurs Diamant I et plus | environ 4 fois plus de parties que Master + | environ 600 000 parties, une à deux semaines de première lecture, 2 à 3 Go de base |
| **Toutes les parties des joueurs Master et plus** | environ 200 000 parties, quelques jours de première lecture, moins de 1 Go | moins de parties que le Diamant I |

## Décision

Un troisième choix, « Master + », à côté de « Mes objets » et de « Spécialistes » (l'ancien « Meilleurs joueurs », inchangé).

- **Lecture de fond, une boucle par serveur** : les joueurs Master et plus sont pris un par un, jamais lus d'abord, puis les plus anciennement lus ; leurs parties Solo/Duo des 63 derniers jours sont listées, puis lues de la plus récente à la plus ancienne, jusqu'à la première d'un patch trop ancien.
- **Une partie n'est lue qu'une fois** : la table `SweptMatches` garde les parties déjà lues. Une lecture (`match-v5`, un appel) donne les dix joueurs ; chaque joueur Master et plus de la partie y est gardé, des deux côtés de la lane.
- **Les mêmes parties servent aux deux choix** : `TopPlayerMatches` reçoit deux marques, `IsSpecialistGame` (lue dans la liste d'un spécialiste) et `IsMasterGame` (joueur Master et plus à la lecture). Une partie déjà lue par l'une des deux recherches n'est pas relue par l'autre, seulement marquée.
- **Les achats** ne sont lus que pour les matchups ouverts, comme pour les spécialistes.
- **Appels** : cette lecture ne prend que 60 % de la limite de Riot (`CanSweepMatches`), sous la recherche des spécialistes (70 %), et laisse le reste aux objets du matchup affiché et aux joueurs suivis.
- **Suivi** : l'API donne la part des joueurs Master et plus déjà lus (`masterProgress`), affichée en barre sous le choix tant qu'elle n'est pas à 100 %.

## Conséquences

- Première lecture estimée à quelques jours par serveur, plus longue sur EUW où joue un joueur suivi ; ensuite, chaque joueur est revu une fois par jour, pour ses seules nouvelles parties.
- La base grossit d'environ 0,5 à 1 Go ; les parties d'un patch trop ancien sont supprimées avec leur trace dans `SweptMatches`.
- Après un redémarrage, le joueur en cours de lecture est relu, sans redemander les parties déjà lues.
- Les joueurs Master ne sont reconnus qu'à la lecture du classement : la migration vieillit le classement d'un jour pour qu'il soit relu dès la mise en ligne.
- Descendre au Diamant I reste possible plus tard : il suffirait d'élargir `IsMaster` aux joueurs lus dans les pages Diamant I.
