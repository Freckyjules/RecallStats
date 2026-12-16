# language: fr
Fonctionnalité: Mes parties d'un matchup
  Pour me rappeler comment se passent mes duels contre un champion,
  je vois, sous mes notes, mes dernières parties de ce matchup,
  avec mes chiffres et ceux de mon adversaire face à face.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Seules mes parties du matchup exact sont listées, des plus récentes aux plus anciennes

    @US-3.5 @smoke
    Scénario: Voir mes 5 dernières parties du matchup, puis les suivantes
      Étant donné que "Zephyr#EUW" a joué 7 parties avec "Ahri" contre "Zed" en "Mid"
      Quand j'ouvre mes parties du matchup "Ahri vs Zed" en "Mid"
      Alors 5 parties sont listées, de la plus récente à la plus ancienne
      Et je peux en voir plus
      Quand je demande les parties suivantes du matchup
      Alors 7 parties sont listées, de la plus récente à la plus ancienne
      Et je ne peux pas en voir plus

    @US-3.5
    Plan du scénario: Ignorer une partie d'un autre matchup
      Étant donné que "Zephyr#EUW" a joué une partie avec "<champion>" contre "<adversaire>" en "<rôle>"
      Quand j'ouvre mes parties du matchup "Ahri vs Zed" en "Mid"
      Alors <nombre> parties sont listées, de la plus récente à la plus ancienne

      Exemples:
        | champion | adversaire | rôle | nombre |
        | Ahri     | Zed        | Mid  | 1      |
        | Ahri     | Garen      | Mid  | 0      |
        | Ahri     | Zed        | Top  | 0      |
        | Lux      | Zed        | Mid  | 0      |

    @US-3.5
    Scénario: Compter toutes les files
      Étant donné que "Zephyr#EUW" a joué une partie "Solo/Duo", une "Flex" et une "Normale"
      Quand j'ouvre mes parties du matchup "Ahri vs Zed" en "Mid"
      Alors les modes des parties listées sont "Normale, Flex, Solo/Duo"

  Règle: Chaque partie met mes chiffres et ceux de mon adversaire face à face

    @US-3.5 @smoke
    Scénario: Voir mon score et celui de mon adversaire
      Étant donné que "Zephyr#EUW" a joué cette partie contre "Zed" :
        | côté       | score      | CS  | objets                                 |
        | moi        | 8 / 2 / 5  | 210 | Malfaisance, Chaussures de sorcier     |
        | adversaire | 3 / 7 / 2  | 185 | Sablier de Zhonya, Sandales de Mercure |
      Quand j'ouvre mes parties du matchup "Ahri vs Zed" en "Mid"
      Alors la partie n° 1 met face à face :
        | côté       | score      | CS  | objets                                 |
        | moi        | 8 / 2 / 5  | 210 | Malfaisance, Chaussures de sorcier     |
        | adversaire | 3 / 7 / 2  | 185 | Sablier de Zhonya, Sandales de Mercure |

    @US-3.5
    Scénario: Compléter une ancienne partie sans les chiffres de l'adversaire
      Étant donné qu'une partie de "Zephyr#EUW" contre "Zed" a été enregistrée sans les chiffres de l'adversaire
      Quand j'ouvre mes parties du matchup "Ahri vs Zed" en "Mid"
      Alors la partie n° 1 montre les chiffres de l'adversaire

    @US-3.5
    Scénario: Montrer quand même la partie si le service Riot ne répond pas
      Étant donné qu'une partie de "Zephyr#EUW" contre "Zed" a été enregistrée sans les chiffres de l'adversaire
      Et que le service Riot est indisponible
      Quand j'ouvre mes parties du matchup "Ahri vs Zed" en "Mid"
      Alors la partie n° 1 affiche le résultat "Victoire"
      Et la liste dit que des détails manquent
