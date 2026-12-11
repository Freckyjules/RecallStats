# 0004. Style graphique Nocturne

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

RecallStats a besoin d'une identité visuelle avant de coder ses premiers écrans. L'application est surtout utilisée **à côté du jeu** : l'écran « Partie en cours » est regardé du coin de l'œil, sur un second écran ou par-dessus une partie, souvent sombre.

## Options envisagées

Quatre styles ont été maquettés sur les mêmes écrans ([propositions-style.html](../design/propositions-style.html)) :

| Option | Avantages | Inconvénients |
|---|---|---|
| Hextech | immersif, proche de l'univers du jeu | chargé, risque d'imiter le client officiel |
| **Nocturne** | sombre, calme, lisible, discret en partie | moins de personnalité |
| Analytique | le plus lisible pour les chiffres | thème clair éblouissant à côté du jeu |
| Arcade | identité forte, énergique | fatigant à la longue |

## Décision

Le style **Nocturne** est retenu : fond sombre, surfaces sans bordures, coins arrondis, un seul accent violet, police Inter. Les règles détaillées sont dans la [charte graphique](../design/charte-graphique.md).

## Conséquences

- Les couleurs, typographies et formes de la charte deviennent des variables CSS partagées par tout le front.
- Aucune autre couleur ne s'ajoute sans mettre la charte à jour.
- Victoire et défaite sont toujours écrites en plus d'être colorées.
- Le thème est sombre uniquement : un thème clair n'est pas prévu.
