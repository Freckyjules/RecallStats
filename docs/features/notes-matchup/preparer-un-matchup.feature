# language: fr
Fonctionnalité: Préparer un matchup
  Pour savoir à quoi m'attendre avant une partie,
  je vois les matchups que je joue le plus, ceux qui me réussissent, ceux qui me posent problème,
  et je cherche mon résultat contre un adversaire.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Mes matchups les plus joués sont affichés avec leur pourcentage de victoires, toutes files confondues

    @US-3.4 @smoke
    Scénario: Voir mes matchups les plus joués
      Étant donné que "Zephyr#EUW" a joué 2 parties avec "Ahri" contre "Lux" en "Mid", dont 1 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 4 parties avec "Ahri" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Quand j'ouvre la page de préparation
      Alors mes matchups les plus joués sont, dans cet ordre :
        | matchup     | rôle | parties | pourcentage |
        | Ahri vs Zed | Mid  | 4       | 75,0 %      |
        | Ahri vs Lux | Mid  | 2       | 50,0 %      |

    @US-3.4
    Scénario: Séparer un même matchup joué dans deux rôles
      Étant donné que "Zephyr#EUW" a joué 3 parties avec "Ahri" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 2 parties avec "Ahri" contre "Zed" en "Top", dont 0 victoires, toutes files confondues
      Quand j'ouvre la page de préparation
      Alors mes matchups les plus joués sont, dans cet ordre :
        | matchup     | rôle | parties | pourcentage |
        | Ahri vs Zed | Mid  | 3       | 100,0 %     |
        | Ahri vs Zed | Top  | 2       | 0,0 %       |

  Règle: À partir de 5 parties, un matchup est difficile sous 50 % de victoires, et un point fort au-dessus

    @US-3.4 @smoke
    Scénario: Séparer les matchups difficiles des points forts
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 1 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Lux" en "Mid", dont 4 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 6 parties avec "Ahri" contre "Garen" en "Mid", dont 3 victoires, toutes files confondues
      Quand j'ouvre la page de préparation
      Alors le seul matchup difficile est "Ahri vs Zed"
      Et le seul point fort est "Ahri vs Lux"

    @US-3.4
    Scénario: Ne pas juger un matchup sur moins de 5 parties
      Étant donné que "Zephyr#EUW" a joué 4 parties avec "Ahri" contre "Zed" en "Mid", dont 0 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 4 parties avec "Ahri" contre "Lux" en "Mid", dont 4 victoires, toutes files confondues
      Quand j'ouvre la page de préparation
      Alors aucun matchup difficile n'est affiché
      Et aucun point fort n'est affiché

    @US-3.4
    Scénario: Signaler un matchup difficile sans note
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 1 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Lux" en "Mid", dont 0 victoires, toutes files confondues
      Et qu'une note libre "Jouer safe avant son niveau 6" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Quand j'ouvre la page de préparation
      Alors le matchup difficile "Ahri vs Lux" est signalé sans note
      Et le matchup difficile "Ahri vs Zed" a 1 note

  Règle: En cherchant un matchup, je vois mon résultat avant d'ouvrir sa page

    @US-3.4
    Scénario: Voir mon résultat sur le matchup cherché
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Quand je choisis le matchup "Ahri" contre "Zed" en "Mid" depuis la page de préparation
      Alors le texte "Mon historique : 5 parties, 60,0 %" est affiché

  Règle: Sans choisir mon champion, je vois mes champions déjà joués contre l'adversaire

    @US-3.4
    Scénario: Comparer mes champions contre un adversaire
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 2 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 4 parties avec "Lux" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 1 parties avec "Garen" contre "Zed" en "Mid", dont 1 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 3 parties avec "Ahri" contre "Garen" en "Mid", dont 3 victoires, toutes files confondues
      Quand je cherche l'adversaire "Zed" en "Mid" sans choisir mon champion
      Alors mes champions contre cet adversaire sont, dans cet ordre :
        | champion | parties | pourcentage |
        | Lux      | 4       | 75,0 %      |
        | Ahri     | 5       | 40,0 %      |
        | Garen    | 1       | 100,0 %     |

    @US-3.4
    Scénario: Signaler un adversaire jamais affronté
      Quand je cherche l'adversaire "Zed" en "Mid" sans choisir mon champion
      Alors aucun de mes champions n'est affiché contre cet adversaire
