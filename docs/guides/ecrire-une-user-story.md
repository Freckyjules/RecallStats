# Écrire une user story

Une user story (US) décrit **un besoin** et **sa valeur**, du point de vue de l'utilisateur. Elle vit dans le backlog (une issue GitHub) et disparaît du travail à faire une fois terminée.

## Format

> **En tant que** <qui>, **je veux** <quoi>, **afin de** <pourquoi>.

Exemple :

> **En tant que** joueur, **je veux** chercher mon compte avec mon Riot ID, **afin de** voir mes statistiques.

## Une bonne US

- **Un seul besoin** : si elle contient « et », elle se découpe probablement en deux.
- **Une valeur claire** : le « afin de » explique pourquoi ça compte.
- **Compréhensible sans connaître la technique** : pas de « appeler l'endpoint X ».
- **Assez petite** pour être terminée rapidement.

## Dans GitHub

- **Titre** : `US-1.1 : Déclarer mon compte avec mon Riot ID`
- **Description** : la phrase « En tant que… » et, si besoin, quelques précisions ou questions ouvertes.
- **Épique** : la US est ajoutée comme sous-issue de son épique (voir [Écrire une épique](ecrire-une-epique.md)).
- **Project** : l'issue est ajoutée au kanban (À faire / En cours / Fait).

Le numéro est `US-X.Y` :

- **X** : le numéro de l'épique (`EPIC-01` → `1`) ;
- **Y** : le numéro de la US dans cette épique, qui recommence à 1 pour chaque épique.

Exemples : `US-1.1`, `US-1.2` (épique 1), `US-2.1` (épique 2). Pas de zéro devant : `US-1.12`, pas `US-1.012`.
Un numéro ne change jamais et n'est jamais réutilisé, même si la US est abandonnée.

## Les critères d'acceptation

Ils ne sont **pas** écrits dans l'issue : ce sont les scénarios Gherkin, rangés dans `docs/features/` et reliés à la US par le tag `@US-1.1`.
Voir [Écrire du Gherkin](ecrire-du-gherkin.md).

## Quand la US est-elle « Fait » ?

1. Les scénarios sont écrits et relus.
2. Le code est fait.
3. Les scénarios passent.
4. La feature et le backlog sont à jour.

## Si le besoin change

On modifie la feature existante et le tag, on met l'issue à jour ou on en crée une nouvelle. On ne laisse jamais le backlog et les features dire deux choses différentes.
