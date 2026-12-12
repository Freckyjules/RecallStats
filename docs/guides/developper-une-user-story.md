# Développer une user story de bout en bout

La méthode suivie pour chaque US, de l'issue au « Fait ». Les règles d'écriture des US et du Gherkin sont dans [Écrire une user story](ecrire-une-user-story.md) et [Écrire du Gherkin](ecrire-du-gherkin.md) ; le lancement du projet dans [Lancer le projet](lancer-le-projet.md).

## 1. Démarrer

1. Lire l'issue `US-X.Y` : la section **Décisions** fait foi, les scénarios tagués `@US-X.Y` dans `docs/features/` sont les critères d'acceptation.
2. Repérer ce qui manque pour la coder : données Riot nécessaires, limites de l'API, données à garder en local. Un choix d'architecture (nouvelle techno, nouveau stockage, contournement d'une limite Riot) donne lieu à un **nouvel ADR** dans `docs/decisions/`.
3. Partir de `dev` à jour et créer la branche `feat/us-X.Y-description-courte` ([Conventions Git](conventions-git.md)).
4. Passer l'issue en **In Progress** sur le kanban.

## 2. Back, couche par couche

Conventions : skills `csharp-conventions` et `aspnet-architecture`. On avance de l'intérieur vers l'extérieur, en compilant à chaque couche.

| Couche | Ce qu'on y ajoute |
|---|---|
| **Domain** | entités (POCO), énumérations, interfaces de dépôt |
| **Application** | DTO d'entrée et de sortie, interface et service du cas d'usage qui renvoie un `Result`, erreurs dans le catalogue `XxxErrors`, interface du client Riot si besoin. Toute la logique métier est ici. |
| **Infrastructure** | configuration EF Core, dépôt `EfXxxRepository`, **migration nommée** (`dotnet ef migrations add NomExplicite`), client Riot (hérite de `RiotApiClient`) |
| **Api** | contrôleur qui appelle le service et traduit le `Result` (`this.ToProblem`), enregistrement dans `Program.cs` |

À retenir :

- Une panne de Riot n'est pas une erreur métier : elle remonte en `ExternalServiceUnavailableException` (503).
- Le front s'appuie sur le `code` stable des erreurs, jamais sur le texte.
- La clé Riot reste dans les *user secrets*, jamais dans un fichier versionné ni dans le front.

## 3. Tests du back

1. **Tests unitaires** du service (`RecallStats.Application.Tests`), avec des faux maison dans `Fakes/` : un comportement par test, nom `Methode_ShouldXxx_WhenYyy`.
2. **Étapes Reqnroll** (`RecallStats.AcceptanceTests/Steps/`), une classe par fonctionnalité :
   - le texte de l'attribut `[Given]`, `[When]`, `[Then]` doit correspondre **mot pour mot** à la ligne du `.feature` (`{string}`, `{int}`, `{word}` pour les valeurs) ;
   - les scénarios passent par la **vraie API** (`WebApplicationFactory`), sur une base SQLite temporaire, avec le faux Riot (`Support/FakeRiot.cs`) et une horloge pilotée (`FakeTimeProvider`) ;
   - un état qui se construit dans le temps (historique, mises à jour) se **rejoue** étape par étape à travers l'API, plutôt que d'être écrit directement en base.
3. Vérifier le compte : le nombre de scénarios verts augmente exactement du nombre de scénarios `@US-X.Y`, et aucun scénario déjà vert ne casse.

## 4. Front

Conventions : skill `angular-architecture` et [charte Nocturne](../design/charte-graphique.md).

1. Le code va dans la feature de l'épique (`features/stats-joueur/` pour EPIC-01) : `models/` (types de l'API), `services/` (appels HTTP seulement), `components/`, `pages/`.
2. **Réutiliser avant d'écrire** :
   - les styles de la charte dans `styles.scss` (`carte`, `bouton-principal`, `bouton-secondaire`, `libelle-section`, `champ`, `message-erreur`, `texte-aide`) ;
   - les briques de `shared/` (`ui/filtres`, `ui/matchup`, `ui/note`, `ui/portrait`, `format/`).
   Tout élément d'affichage qui servira ailleurs va dans `shared/`.
3. Les messages d'erreur sont choisis d'après le `code` (`services/messages-erreur.ts`).
4. Pour un graphique : skill `dataviz` (forme, couleur validée, survol, accessibilité, puis capture d'écran pour vérifier).
5. Tests Vitest sur chaque composant : affichage, appels HTTP envoyés, messages d'erreur.

## 5. Vérifier de bout en bout

1. Lancer l'API et le front, puis ouvrir http://localhost:4200.
2. Essayer le cas normal **avec la vraie API Riot**, puis chaque cas d'erreur des scénarios (Riot indisponible, période invalide…).
3. Quand les vraies données ne suffisent pas (un historique vide, par exemple), lancer l'API sur une **copie** de la base complétée de données fictives (variable `ConnectionStrings__RecallStats`) ; ne jamais modifier la vraie base.
4. Regarder l'écran (capture) : débordements, chevauchements, respect de la charte.
5. Relancer tous les tests : `dotnet test backend/RecallStats.slnx`, `npm --prefix frontend test -- --watch=false` et `npm --prefix desktop test`.

## 6. Livrer

1. Commits par couche, au format des [Conventions Git](conventions-git.md) : `feat(application)`, `feat(infrastructure)`, `feat(api)`, `test`, `feat(front)`, `docs`.
2. Pousser et ouvrir la PR vers `dev`, titre au format commit, corps avec `Closes #N`, le contenu et les tests.
3. Attendre la **CI verte** : elle est obligatoire pour fusionner.
4. Fusionner en merge commit, **sans supprimer la branche**.
5. Vérifier la [Living Doc](https://freckyjules.github.io/RecallStats/) : les scénarios de l'US sont verts.
6. Passer l'issue en **Done** et la fermer, avec un commentaire qui renvoie à la PR.

Une US est **Fait** quand ses scénarios sont écrits et relus, le code est fait, les scénarios passent, et la feature et le backlog sont à jour.

## Pièges déjà rencontrés

| Piège | Parade |
|---|---|
| Riot répond 401 « Unknown apikey » | la clé de développement expire après 24 h ; une clé toute neuve peut aussi mettre un moment à être acceptée |
| Riot répond 400 sur un joueur connu | la clé vient d'une autre application Riot : les PUUID sont chiffrés selon la clé. Le relevé automatique retrouve le joueur par son Riot ID ([ADR 0012](../decisions/0012-releve-automatique-du-rang-des-joueurs-suivis.md)) |
| La compilation échoue, DLL verrouillées | une API lancée tourne encore : l'arrêter avant de compiler |
| `dotnet ef` ne trouve pas le `DbContext` | un service n'est pas enregistré dans `Program.cs` (lancer avec `--verbose` pour le voir) |
| Une copie de la base n'a pas les dernières données | SQLite garde les écritures récentes dans `-wal` : copier aussi `-wal` et `-shm` |
| Un remplacement de texte échoue sur un fichier sorti par Git | fins de ligne Windows (CRLF) : passer par un outil qui les gère |
| Une étape Gherkin avec des parenthèses ne se relie pas | dans une expression Cucumber, `(s)` veut dire « s facultatif » : utiliser une expression régulière |
| Une donnée datée de « maintenant » sort d'une période | les fins d'intervalle sont exclues : prévoir une marge |
| Riot renvoie les parties de la plus récente à la plus ancienne | les faux Riot doivent faire de même |
| Un scénario d'une autre US passe au vert sans avoir été codé | une étape partagée l'interprète mal : lever `PendingStepException` pour le cas non géré, jamais laisser un faux vert |
| Tester la partie en cours sans lancer de partie | un petit serveur HTTPS local sur le port 2999, avec un certificat auto-signé, suffit à jouer le rôle du jeu, lu par l'application PC (`npm --prefix desktop start`) ; l'arrêter ensuite, sinon le vrai jeu ne peut pas ouvrir son API |
| Riot ne liste pas toute la saison | `match-v5` oublie les parties les plus anciennes : ne pas s'attendre à retrouver le total de `league-v4` |
