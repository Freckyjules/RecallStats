# Conventions Git

Ce guide reprend la convention Git globale (skill `git-conventions` du repo `Dev-Conventions`) et l'applique à RecallStats. Les points propres au projet sont signalés par **📌 RecallStats**.

## 1. Messages de commit

```
type(portée): description
type: description
```

### Type

Anglais, minuscules :

| type | usage |
|---|---|
| `feat` | nouvelle fonctionnalité |
| `fix` | correction de bug |
| `docs` | documentation uniquement |
| `test` | ajout ou modification de tests |
| `refactor` | changement de code sans changer le comportement |
| `chore` | config, dépendances, outillage, nettoyage |
| `style` | mise en forme, sans impact sur le code |

Extensible si besoin : `perf`, `ci`, `build`.

### Portée

Facultative, **un seul mot en minuscules**, la zone touchée : `api`, `front`, `domain`, `application`, `infrastructure`, `auth`, `db`, `tests`, `ci`, `docker`, `deps`…

**📌 RecallStats** : portées courantes : `back`, `front`, `desktop`, `docs`, `features`.

### Description

- En **français**, sans majuscule initiale, sans point final, ligne complète ≤ 72 caractères.
- **Forme nominale** : « ajout de… », « correction de… », « suppression de… », jamais l'impératif (« ajoute… », « corrige… »). Décrit **ce que fait** le commit.

### Corps (optionnel)

En français, explique le **pourquoi**, pas le diff.

### Interdit

❌ Aucune ligne `Co-Authored-By: Claude`, aucune attribution d'assistant IA ou d'outil de génération, ni dans le commit, ni dans la pull request.

### Exemples

```
chore: initialisation de la solution
feat(back): ajout de la recherche d'un joueur par Riot ID
fix(front): affichage du rang quand le joueur n'est pas classé
refactor(back): extraction du client de l'API Riot
docs: ajout des conventions git
```

À éviter : `Update` (pas de type) · `feat(back): ajoute la recherche` (impératif) · `feat: Ajout de la recherche` (majuscule) · `fix bug` (pas de `:`) · `feat(BACK): …` (portée en majuscules) · un résumé de 100 caractères.

## 2. Branches

```
main                             code livré
  └─ dev                         branche d'intégration
       ├─ feat/us-001-recherche-joueur
       └─ fix/us-002-rang-non-affiche
```

### Branche d'intégration

C'est la branche où arrive le travail en cours, avant d'aller sur `main`. Un projet suit **l'un des deux modèles**, jamais les deux :

| Modèle | Branche d'intégration | Cycle |
|---|---|---|
| **Continu** | `dev` | permanente ; `dev` → `main` lors d'une version |
| **Par sprint** | `sprint-1`, `sprint-2`… | `sprint-N` part d'un `main` à jour ; en fin de sprint, PR `sprint-N` → `main`, puis `sprint-N+1` part de `main`. Les branches de sprint fusionnées sont **conservées** (historique) |

**📌 RecallStats** : modèle **continu**, branche d'intégration **`dev`**.

### Règles

- On ne code **jamais** directement sur `main` ni sur `dev`.
- Chaque tâche = une branche partant de `dev` à jour, réintégrée par pull request.
- **Aucune branche n'est jamais supprimée**, ni locale ni distante, même après fusion : tâches et versions, tout est conservé comme historique. Pas de `git branch -d`, pas de `git push --delete`, et décocher « Supprimer la branche source » à la création d'une pull request.

### Nom des branches de tâche

**📌 RecallStats** : la convention globale (`type/description-courte`) est précisée ici avec des choix propres au projet.

#### Nommer sa branche en 3 étapes

**1. Le type : qu'est-ce que je fais ?**

| Je… | Type |
|---|---|
| ajoute ou complète une fonctionnalité (code) | `feat` |
| corrige un bug | `fix` |
| écris uniquement de la doc, des guides ou des `.feature` | `docs` |
| ajoute ou modifie des tests automatisés (steps Reqnroll, xUnit) | `test` |
| réorganise du code sans changer le comportement | `refactor` |
| touche à l'outillage, la config, les dépendances, l'initialisation | `chore` |
| change uniquement la mise en forme | `style` |

**2. La US : la tâche vient-elle d'une user story ?**

- **Oui** → `us-` suivi de son numéro **toujours sur 3 chiffres** : `us-001`, `us-012`, `us-120`.
- **Non** → rien. On n'invente jamais de numéro.

**3. La description : de quoi parle la branche ?**

- 3 à 5 mots, en français, minuscules, **sans accents**, séparés par des tirets.
- Elle reprend l'idée du titre de la US, pas son texte complet.

**Résultat :**

```
type/us-001-description-courte     tâche liée à une US
type/description-courte            tâche sans US
```

#### Cas particuliers

| Situation | Règle | Exemple |
|---|---|---|
| La tâche touche plusieurs US | La tâche est trop grosse : **une branche par US**. | `feat/us-002-…` puis `feat/us-003-…` |
| On écrit les scénarios d'une US avant le code | Type `docs`, avec le numéro de la US. | `docs/us-001-scenarios-recherche-joueur` |
| On automatise les scénarios d'une US | Type `test`, avec le numéro de la US. | `test/us-001-steps-recherche-joueur` |
| On corrige un bug sur une fonctionnalité déjà livrée | Type `fix`, avec le numéro de la US d'origine si on la connaît. | `fix/us-002-rang-non-affiche` |
| On travaille sur une épique sans US précise | Interdit : on rattache le travail à une US, ou on en crée une. | |
| On initialise une partie du projet | Type `chore`, sans numéro. | `chore/initialisation-backend` |

#### Exemples

| ✅ | ❌ | Pourquoi |
|---|---|---|
| `feat/us-001-recherche-joueur` | `feature/us-001-recherche` | `feature` n'est pas un type |
| `fix/us-002-rang-non-affiche` | `fix/US-002-Rang` | majuscules, trop vague |
| `feat/us-012-graphique-rang` | `feat/us-12-graphique-rang` | numéro pas sur 3 chiffres |
| `feat/us-002-affichage-rang` | `feat/us-002-us-003-rang-et-roles` | deux US : une branche par US |
| `feat/us-007-ecrire-note-matchup` | `feat/us-007-écrire-note` | accents |
| `chore/initialisation-solution` | `chore/us-000-init` | pas de US : pas de numéro inventé |
| `docs/conventions-git` | `docs/maj` | description trop vague |

Branches de sprint (si le modèle par sprint est utilisé) : `sprint-` + numéro, sans espace (`sprint-1`, jamais `sprint 1` ni `Sprint1`).

## 3. Workflow

### Ce que Claude fait selon la demande

Faire **exactement** ce qui est demandé, pas plus. Chaque mot inclut les étapes précédentes :

| Demande | Action |
|---|---|
| « commit » | commit, **sans** push |
| « push » | commit (s'il reste des changements) + push |
| « crée la PR » | commit + push + création de la pull request vers `dev` |
| « fusionne » | commit + push + PR + fusion de la PR (merge commit, sans squash, **sans supprimer la branche**) |

Jamais de push, de PR ou de fusion sans l'un de ces mots. Jamais de fusion directe sans PR.

### Commandes

```bash
git switch dev && git pull
git switch -c feat/us-001-recherche-joueur
# petits commits cohérents : chacun doit compiler et respecter le §1
git push -u origin feat/us-001-recherche-joueur
# pull request vers dev, titre au format d'un message de commit
```

- Fusion en merge commit `--no-ff`, **pas de squash** : tous les commits arrivent sur `dev`, d'où l'exigence de messages propres.
- Nettoyer la branche (regrouper les `wip`, corriger un message) avant d'ouvrir la pull request.
- Vers `main` : uniquement lors d'une version.

### Livrer une version

1. Ouvrir une pull request `dev` → `main`, titre au format d'un commit (ex. `chore: livraison du MVP 1`).
2. Fusionner en merge commit, sans supprimer `dev`.

### Modèle par sprint (non utilisé ici)

Terminer un sprint :

1. Ouvrir une pull request `sprint-N` → `main`, titre au format d'un commit (ex. `chore: fin du sprint 2`).
2. Après fusion, **ne pas supprimer** `sprint-N` : elle reste comme trace du sprint.
3. Démarrer le sprint suivant.

Démarrer un sprint :

```bash
git switch main && git pull
git switch -c sprint-2
git push -u origin sprint-2
```

Puis remplacer le numéro dans la phrase « Branche d'intégration Git » du `CLAUDE.md`.

## 4. Le lien avec la gestion de projet

**📌 RecallStats** : la US `US-001` (issue GitHub) → la branche `feat/us-001-…` → la pull request vers `dev` → les scénarios tagués `@US-001`.

Voir aussi [Écrire une user story](ecrire-une-user-story.md).
