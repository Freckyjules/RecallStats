# 0002. Gestion de projet : épiques et US sur GitHub, Gherkin en français

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

Le projet suit une démarche BDD : chaque besoin est décrit par une user story, et ses critères d'acceptation par des scénarios Gherkin. Il faut savoir quelle US est terminée et retrouver facilement les scénarios d'une US.

## Options envisagées

- Backlog dans un fichier Markdown du dépôt, ou **issues GitHub** avec un kanban.
- Regroupement par **milestones** (étapes de livraison) ou par **épiques** (thèmes).
- Fichiers `.feature` rangés par US ou par sprint, ou **par fonctionnalité**.
- Gherkin en anglais ou **en français**.

## Décision

- **Épiques** : issues GitHub parentes `EPIC-01`, `EPIC-02`…, label `epique`.
- **User stories** : issues GitHub, sous-issues de leur épique, numérotées `US-X.Y` (X = épique, Y = US dans l'épique), label `user-story`.
- **Pas de milestones** : les épiques sont le seul niveau de regroupement.
- **Suivi** : un GitHub Project en vue kanban.
- **Gherkin** : en français (`# language: fr`), dans `docs/features/<domaine>/<nom>.feature`, rangé par fonctionnalité. Chaque scénario porte le tag `@US-X.Y` de sa story.
- **Branches** : `type/us-X.Y-description-courte` à partir de `dev`.

Le détail est dans les [guides](../guides/).

## Conséquences

- Les numéros GitHub (`#4`) ne correspondent pas aux numéros de US (`US-1.1`) : le titre de l'issue porte toujours le vrai identifiant.
- Les décisions prises sur une US sont notées dans son issue, et ses scénarios dans les `.feature`.
- Le Gherkin en français demande la ligne `# language: fr`, que Reqnroll et Cucumber savent lire.
