# 0015. Objets achetés lus dans la chronologie des parties

- **Date** : 12/12/2026
- **Statut** : Acceptée

## Contexte

US-5.1 montre les objets les plus joués sur un matchup, **dans l'ordre d'achat**. Le détail d'une partie, déjà lu (`match-v5`), ne donne que les objets présents à la fin, sans ordre et sans ceux qui ont été vendus.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Objets de fin de partie | aucun appel de plus | pas d'ordre d'achat, objets vendus perdus |
| **Chronologie de la partie** (`match-v5`, `timeline`) | ordre exact, achats annulés connus | un appel de plus par partie, jusqu'à 1 Mo chacun |

Pour ce qui est gardé en base : les objets déjà triés (terminés, chaussures), ou **les achats bruts**.

## Décision

- La synchronisation ([ADR 0008](0008-lecture-progressive-des-parties-de-la-saison.md)) lit d'abord les parties, puis les chronologies, **dans le même paquet de 12 appels** : la limite de Riot reste respectée. Les parties les plus récentes passent en premier.
- Seules les parties avec un adversaire de lane sont lues, remakes exclus.
- `PlayedMatches.PurchasedItems` garde les **identifiants bruts des achats**, dans l'ordre, une fois les annulations retirées. `null` veut dire « pas encore lu », une liste vide « lu, sans achat ».
- Le tri se fait **à l'affichage**. Data Dragon ne dit pas quels objets sont terminés : on le déduit (fabriqué, achetable, sans suite achetable, au moins 1500 pièces d'or). Les chaussures sont reconnues par leur étiquette, ou par leur modèle de base.
- Un objet retiré du jeu pendant la saison est retrouvé dans la première version de la saison.

## Conséquences

- Changer une règle de tri ne demande pas de relire les parties chez Riot.
- Une saison de 800 parties demande environ 16 minutes de plus, une seule fois par joueur, application ouverte.
- Les objets de quête des supports, presque gratuits, ne comptent pas.
- Un objet ajouté puis retiré en cours de saison resterait inconnu : il serait ignoré, et les suivants avanceraient d'une place.
- Sans Data Dragon, l'écran affiche « Aucun objet connu sur ce matchup ».
