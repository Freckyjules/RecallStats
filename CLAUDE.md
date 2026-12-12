# RecallStats

Application desktop (Electron + Angular) avec un back ASP.NET Core, pour mémoriser ses matchups sur League of Legends : stats du joueur, détection de la partie en cours, notes personnelles par matchup.

## Structure

- `backend/` : API ASP.NET Core
- `frontend/` : application Angular (indépendante d'Electron, utilisable seule dans un navigateur)
- `desktop/` : application PC Electron (fenêtre, lecture de la partie dans le client LoL local, overlay plus tard)
- `docs/` : documentation, guides, décisions d'architecture et features Gherkin

## Langue

Règle de base : **seul ce que le compilateur lit est en anglais** (noms de classes, de propriétés, de méthodes, de variables, de types, de tests, et les fichiers de code qui portent ces noms). **Tout le reste est en français.**

- Documentation, guides, commentaires, logs, messages utilisateur : français.
- Noms des fichiers et dossiers de documentation : français, en minuscules, sans accents, mots séparés par des tirets (`ecrire-du-gherkin.md`, `compte-joueur.feature`).
- Fichiers `.feature` (Gherkin) : français, avec `# language: fr` en première ligne et les mots-clés français (Fonctionnalité, Règle, Scénario, Étant donné, Quand, Alors…).
- Issues GitHub (user stories) : français.

## Git

Branche d'intégration Git : `dev` (modèle continu, skill `git-conventions`).

Particularité du projet : les branches de tâche liées à une US portent son numéro, `type/us-X.Y-description-courte` (ex. `feat/us-1.1-compte-joueur`). Sans US, le format reste `type/description-courte`. Détails (commits, branches, workflow) dans [Conventions Git](docs/guides/conventions-git.md).

## Gestion de projet

- Une épique = une issue GitHub parente, numérotée `EPIC-01`, `EPIC-02`…, avec le label `epique`. Ses US sont ses sous-issues.
- Une user story = une issue GitHub, numérotée `US-X.Y` : X = numéro de l'épique, Y = numéro de la US dans cette épique, qui recommence à 1 pour chaque épique (`US-1.1`, `US-1.2`, `US-2.1`…).
- Les US sont regroupées par épique (pas de milestones) et suivies dans un GitHub Project (kanban).
- Les `.feature` sont rangés **par fonctionnalité**, jamais par US ni par sprint : `docs/features/<domaine>/<nom>.feature`.
- Chaque scénario porte le tag `@US-X.Y` de la story qui l'a demandé.
- Une story n'est « Fait » que si ses scénarios sont écrits et relus, le code est fait, les scénarios passent, et la feature et le backlog sont à jour.

## Guides

- [Écrire une épique](docs/guides/ecrire-une-epique.md)
- [Écrire une user story](docs/guides/ecrire-une-user-story.md)
- [Écrire du Gherkin](docs/guides/ecrire-du-gherkin.md)
- [Développer une user story de bout en bout](docs/guides/developper-une-user-story.md) : **à suivre pour coder chaque US**, de l'issue à la fusion
- [Conventions Git](docs/guides/conventions-git.md)
- [Lancer le projet](docs/guides/lancer-le-projet.md) : prérequis, clé Riot, lancement et tests
- [Se connecter au Pi](docs/guides/se-connecter-au-pi.md) : connexion SSH au serveur par le tunnel Cloudflare
- [Déployer l'API](docs/guides/deployer-l-api.md) : image Docker, Portainer, première installation sur le Pi
- [Publier l'application PC](docs/guides/publier-l-application-pc.md) : installeur Windows, releases GitHub, mise à jour automatique
- [Charte graphique (Nocturne)](docs/design/charte-graphique.md) : à respecter pour tout écran du front et du desktop

## Décisions d'architecture

Les décisions importantes (technologie, architecture, organisation) sont notées en ADR dans [docs/decisions/](docs/decisions/README.md). Toute nouvelle décision de ce type donne lieu à un nouvel ADR ; un ADR accepté ne se modifie pas, il est remplacé par un nouveau.
