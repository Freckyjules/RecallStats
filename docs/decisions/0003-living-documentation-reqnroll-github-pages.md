# 0003. Living Documentation générée par Reqnroll et publiée sur GitHub Pages

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

Les scénarios Gherkin doivent pouvoir se lire facilement, sans ouvrir les `.feature` : une **Living Documentation** qui montre toutes les fonctionnalités, y compris les scénarios pas encore automatisés, et indique lesquels passent.

Il y aura des tests côté back (.NET) **et** côté front (Angular), qui s'appuient sur les mêmes scénarios.

Le dépôt GitHub est privé.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| SpecFlow+ LivingDoc | l'outil historique | abandonné avec SpecFlow |
| **Formateur HTML de Reqnroll (v3+)** | intégré, remplaçant officiel de LivingDoc, montre aussi les scénarios non automatisés (« non définis ») | une seule page, pas de personnalisation |
| Expressium LivingDoc | rendu plus riche (arborescence, filtres) | outil tiers, à ajouter si le rendu intégré ne suffit pas |

## Décision

- Les `.feature` restent dans **`docs/features/`**, source unique : les projets de tests back et front viennent les y chercher.
- Les tests back utilisent **Reqnroll** et son **formateur HTML** pour produire la page.
- Une **GitHub Action** lance les tests à chaque push et publie la page sur **GitHub Pages** (disponible sur un dépôt privé grâce à GitHub Pro, inclus dans GitHub Education).
- Plus tard, les résultats des tests front, au même format standard (Cucumber Messages), seront fusionnés dans la même page.

## Conséquences

- Avec GitHub Pro, **le site Pages est public** même si le dépôt est privé : les scénarios seront lisibles par toute personne ayant l'adresse.
- Le projet de tests doit référencer des `.feature` situés en dehors de son dossier.
- Tant que le code n'existe pas, les scénarios apparaissent comme « non définis » : c'est voulu.
- Si le rendu intégré ne suffit pas, Expressium LivingDoc pourra le remplacer sans changer les `.feature`.
