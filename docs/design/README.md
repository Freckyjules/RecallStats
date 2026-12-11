# Style graphique

Ce dossier rassemble les propositions de style graphique de RecallStats, avant de choisir une charte.

## Voir les propositions

Ouvrir [propositions-style.html](propositions-style.html) dans un navigateur, puis passer d'un style à l'autre avec la barre du haut.
Chaque style est appliqué aux **mêmes écrans réels** de l'application, avec les données des scénarios :

- la palette et la typographie ;
- l'écran **Statistiques** : rang, victoires/défaites, stats par rôle, évolution du rang (US-1.2, US-1.3, US-1.4) ;
- l'écran **Partie en cours** : matchup, historique et notes (US-2.1, US-2.2, US-3.2) ;
- l'écran **Note après la partie** (US-3.1).

Les portraits de champions et les emblèmes de rang sont remplacés par des initiales : les images officielles de Riot seront chargées depuis Data Dragon dans l'application.

## Les quatre propositions

| N° | Style | Ambiance | Points forts | Points faibles |
|---|---|---|---|---|
| 1 | **Hextech** | bleu nuit, or et turquoise, titres en capitales à empattements, angles coupés | immersif, cohérent avec l'univers du jeu | plus chargé, risque de « copie » du client LoL |
| 2 | **Nocturne** | sombre minimaliste, surfaces douces, un seul accent violet | calme, lisible, discret pendant la partie | moins de personnalité |
| 3 | **Analytique** | clair, dense, chiffres en police à chasse fixe | le plus lisible pour les chiffres | éblouissant à côté du jeu, souvent sombre |
| 4 | **Arcade** | noir, néons cyan et magenta, typo condensée | énergique, identité forte | fatigant à la longue, à doser |

## Points d'attention pour le choix

- **L'écran Partie en cours** est regardé du coin de l'œil, à côté ou par-dessus un jeu sombre : un thème sombre et sobre y est plus confortable.
- **Victoire / défaite** doivent rester distinguables autrement que par la couleur (texte « V » / « D », libellés), pour les daltoniens.
- **Marques Riot** : s'inspirer de l'ambiance du jeu est permis, mais pas reprendre ses logos ni imiter son interface au point de faire croire à un produit officiel.
- On peut **mélanger** : par exemple la structure de Nocturne avec l'accent or de Hextech.

## Décision

Style retenu : **Nocturne** ([ADR 0004](../decisions/0004-style-graphique-nocturne.md)). Les règles à suivre sont dans la [charte graphique](charte-graphique.md).
