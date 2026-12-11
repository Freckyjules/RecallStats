# Écrire une épique

Une épique regroupe plusieurs user stories autour d'**un même grand thème** du produit. Elle répond à la question « de quoi ça parle ? », là où le milestone répond à « quand est-ce livré ? ».

| | Épique | User story | Milestone |
|---|---|---|---|
| Question | De quoi ça parle ? | Quel besoin précis ? | Quand ? |
| Taille | grande, plusieurs US | petite, terminée vite | une étape de livraison |
| Durée de vie | longue, peut couvrir plusieurs milestones | courte | jusqu'à la livraison |
| Exemple | Stats du joueur | US-002 : Voir mon rang | MVP 1 |

## Format

> **Objectif** : ce que l'utilisateur pourra faire une fois l'épique terminée, et pourquoi c'est utile.

Exemple :

> **Objectif** : le joueur peut consulter ses statistiques (rang, victoires, rôles, évolution) pour savoir où il en est et comment il progresse.

## Une bonne épique

- **Un thème métier**, compréhensible par un joueur : « Notes de matchup », pas « Base de données ».
- **Un objectif clair** : on sait quand elle est terminée.
- **Plusieurs US** : si elle n'en contient qu'une, c'est une simple US.
- **Pas de détail technique** : comme les US et le Gherkin, elle parle de l'utilisateur.

## Dans GitHub

Une épique est une **issue parente** et ses US sont ses **sous-issues** (sub-issues).

- **Titre** : `EPIC-01 : Stats du joueur`
- **Description** : l'objectif et, si besoin, ce qui est hors périmètre.
- **Label** : `epique`
- **Sous-issues** : les US qui la composent. GitHub affiche une barre de progression.
- **Milestone** : aucun. Ce sont ses US qui ont un milestone, car une épique peut s'étaler sur plusieurs.

La numérotation est continue (`EPIC-01`, `EPIC-02`…) et ne change jamais.

## Le lien avec les features

Une épique correspond en général à un **domaine** des features : `EPIC-01 : Stats du joueur` → `docs/features/stats-joueur/`.
Les scénarios ne portent pas de tag d'épique : le tag `@US-xxx` suffit, l'épique se retrouve à partir de la US.

## Quand l'épique est-elle terminée ?

Quand toutes ses US sont « Fait ». On ferme alors l'issue de l'épique.
Si on découvre un nouveau besoin sur le même thème, on ajoute une US à l'épique tant qu'elle est ouverte. Sinon, on crée une nouvelle épique.

Voir aussi [Écrire une user story](ecrire-une-user-story.md) et [Écrire du Gherkin](ecrire-du-gherkin.md).
