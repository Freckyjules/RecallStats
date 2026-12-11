# Écrire du Gherkin

Le Gherkin décrit **comment l'application doit se comporter**, avec des exemples concrets. Il vit dans des fichiers `.feature`, versionnés dans Git, et reste vrai tant que le produit ne change pas.

Les `.feature` sont écrits **en français**, avec le vocabulaire du métier et sans détail technique. Les noms de fichiers et de dossiers aussi : en minuscules, sans accents, mots séparés par des tirets.

## Où ranger les fichiers

Par **fonctionnalité**, jamais par US ni par sprint :

```
docs/features/
├── recherche-joueur/
│   └── recherche-joueur.feature
├── stats-joueur/
│   └── stats-joueur.feature
├── partie-en-cours/
│   └── partie-en-cours.feature
└── notes-matchup/
    └── notes-matchup.feature
```

À éviter : `sprint-1/US-001.feature`, `tests-dev.feature`.
Une fonctionnalité par fichier, avec un nom explicite et stable.

## Écrire en français

Chaque fichier commence par cette ligne, qui indique à Gherkin (et plus tard à Reqnroll) d'utiliser les mots-clés français :

```gherkin
# language: fr
```

## Les mots-clés

| Mot-clé | Équivalent anglais | Rôle |
|---|---|---|
| `Fonctionnalité` | `Feature` | une capacité du produit |
| `Règle` | `Rule` | une règle métier, formulée comme la dirait le client, en une phrase |
| `Scénario` | `Scenario` | un exemple concret de la règle |
| `Étant donné` | `Given` | la situation de départ |
| `Quand` | `When` | l'action |
| `Alors` | `Then` | le résultat observable |
| `Et` / `Mais` | `And` / `But` | prolonge l'étape précédente |
| `Contexte` | `Background` | le contexte commun à tous les scénarios du fichier (à garder court) |
| `Plan du scénario` + `Exemples` | `Scenario Outline` + `Examples` | un même comportement avec plusieurs valeurs |

## Exemple

```gherkin
# language: fr
Fonctionnalité: Recherche d'un joueur

  Règle: Un joueur peut être trouvé avec un Riot ID valide
    @US-001 @smoke
    Scénario: Trouver un joueur avec un Riot ID valide
      Étant donné que le Riot ID "Faker#KR1" existe
      Quand l'utilisateur recherche "Faker#KR1"
      Alors le rang et le pourcentage de victoires du joueur sont affichés

    @US-001
    Scénario: Refuser un Riot ID inconnu
      Étant donné que le Riot ID "Nobody#0000" n'existe pas
      Quand l'utilisateur recherche "Nobody#0000"
      Alors le message "Joueur introuvable" est affiché
```

## Les règles d'écriture

1. **Un scénario, un comportement.** Pas de second `Quand` après un `Alors`.
2. **Le titre annonce le comportement** : « Refuser un Riot ID inconnu », pas « Test 1 ».
3. **Chaque `Règle` a au moins un scénario.** Une règle sans exemple n'est pas vérifiée.
4. **Un résultat observable.** Pas de « Alors ça marche » : dire ce qu'on voit.
5. **Des cas précis.** Pas « un joueur » mais « un joueur classé Or II ». Penser aux cas d'erreur et aux limites.
6. **Pas de détail technique.** Pas de « clique sur le bouton #submit » ni de « appelle l'API ».
7. **Chaque scénario se comprend et s'exécute seul**, sans dépendre d'un autre.
8. **La même phrase pour la même action**, pour n'avoir qu'un seul step à coder plus tard.

## Reformuler un besoin technique

Le Gherkin décrit **ce que l'utilisateur voit et vit**, jamais **comment c'est construit**. Le « comment » ira dans le code des steps, pas dans le `.feature`.

Pour chaque besoin technique, se demander : **qu'est-ce que l'utilisateur remarquerait si ça marchait, ou si ça ne marchait pas ?** C'est ça qu'on écrit.

| Besoin technique | ❌ Trop technique | ✅ Côté utilisateur |
|---|---|---|
| Cache des stats | `Alors les données sont lues depuis SQLite` | `Alors mes dernières stats sont affichées même sans connexion internet` |
| Limite d'appels Riot | `Quand l'API renvoie une erreur 429` | `Quand le service Riot est saturé` puis `Alors le message "Réessayez dans quelques instants" est affiché` |
| Détection de partie | `Étant donné une interrogation toutes les 30 secondes` | `Quand je lance une partie` puis `Alors mes notes du matchup s'affichent en moins d'une minute` |
| Appel à l'API Riot | `Quand l'app appelle /riot/account/v1/...` | `Quand je recherche "Faker#KR1"` |
| Sauvegarde en base | `Alors une ligne est insérée dans la table des notes` | `Alors ma note s'affiche la prochaine fois que je joue ce matchup` |

On ne vérifie pas que la note est **enregistrée**, on vérifie qu'elle **revient au bon moment** : c'est ça qui a de la valeur pour le joueur.

**Le test du joueur** : imaginer la phrase lue par un joueur de LoL qui ne code pas. S'il ne la comprend pas, il faut la reformuler.

**Si aucune conséquence n'est visible** (structure de la base, choix d'une librairie, protection de la clé API…), ce n'est **pas du Gherkin**. Ça se teste avec des tests unitaires ou d'intégration (xUnit), ou ça reste une décision d'architecture documentée.

## Contexte ou Plan du scénario ?

- **Contexte** : plusieurs scénarios répètent le même `Étant donné`.
- **Plan du scénario** : plusieurs scénarios sont identiques et seule une valeur change.

```gherkin
Plan du scénario: Refuser un Riot ID mal formé
  Quand l'utilisateur recherche "<riot_id>"
  Alors le message "Riot ID invalide" est affiché

  Exemples:
    | riot_id     |
    | Faker       |
    | #KR1        |
    | Faker#      |
```

## Les tags

| Tag | Usage |
|---|---|
| `@US-001` | lie le scénario à la user story qui l'a demandé (**obligatoire**) |
| `@smoke` | petit ensemble de scénarios essentiels, pour une confiance rapide |

Un scénario peut porter plusieurs tags. Un nouveau tag doit être ajouté ici avant d'être utilisé.

## Quand une règle change

1. Confirmer la règle avec le métier.
2. Modifier la fonctionnalité existante, pas en créer une nouvelle.
3. Mettre à jour le tag `@US-xxx` et le backlog.
4. Relire.

Voir aussi [Écrire une user story](ecrire-une-user-story.md).
