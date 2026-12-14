# language: fr
Fonctionnalité: Liste des parties
  Pour retrouver d'un coup d'œil ce que j'ai joué,
  je consulte mes dernières parties avec leur détail,
  et les LP que chacune m'a rapportés ou coûtés.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
    Et que "Zephyr#EUW" est classé "Or II" avec 90 LP en "Solo/Duo"
    Et que mon rang est déjà relevé

  Règle: Chaque partie montre son résultat, mes chiffres, mes objets et les dix champions

    @US-1.7 @smoke
    Scénario: Voir le détail d'une partie
      Étant donné que "Zephyr#EUW" a joué cette partie :
        | mode          | Normale                             |
        | résultat      | Victoire                            |
        | champion      | Ahri                                |
        | score         | 13 / 5 / 7                          |
        | CS            | 275                                 |
        | part de kills | 43                                  |
        | objets        | Malfaisance, Chaussures de sorcier  |
        | rune          | Électrocution                       |
        | sorts         | Saut éclair, Embrasement            |
        | durée         | 29 min 26 s                         |
        | équipe bleue  | Garen, Viktor, Zed, Lux, Leona      |
        | équipe rouge  | Darius, Yasuo, Ahri, Jinx, Thresh   |
      Quand j'ouvre la liste de mes parties
      Alors la partie n° 1 affiche :
        | mode          | Normale                             |
        | résultat      | Victoire                            |
        | champion      | Ahri                                |
        | score         | 13 / 5 / 7                          |
        | CS            | 275                                 |
        | part de kills | 43                                  |
        | objets        | Malfaisance, Chaussures de sorcier  |
        | rune          | Électrocution                       |
        | sorts         | Saut éclair, Embrasement            |
        | durée         | 29 min 26 s                         |
        | équipe bleue  | Garen, Viktor, Zed, Lux, Leona      |
        | équipe rouge  | Darius, Yasuo, Ahri, Jinx, Thresh   |

  Règle: Les parties classées montrent les LP gagnés ou perdus

    @US-1.7 @smoke
    Plan du scénario: Voir les LP d'une partie classée
      Quand "Zephyr#EUW" termine une partie "Solo/Duo" par une "<résultat>" et passe "<rang>" avec <lp> LP
      Et que j'ouvre la liste de mes parties
      Alors la partie n° 1 affiche les LP "<affichage>"

      Exemples:
        | résultat | rang    | lp | affichage |
        | Victoire | Or I    | 10 | +20 LP    |
        | Défaite  | Or II   | 69 | -21 LP    |
        | Défaite  | Or II   | 90 | 0 LP      |

    @US-1.7
    Scénario: Ne pas montrer de LP dans un mode sans classement
      Étant donné que "Zephyr#EUW" a gagné une partie "Normale"
      Quand j'ouvre la liste de mes parties
      Alors la partie n° 1 n'a pas de ligne de LP

    @US-1.7
    Scénario: Ne pas montrer de LP pour un remake
      Étant donné que "Zephyr#EUW" a joué une partie "Solo/Duo" annulée en remake
      Quand j'ouvre la liste de mes parties
      Alors la partie n° 1 affiche le résultat "Remake"
      Et la partie n° 1 n'a pas de ligne de LP

    @US-1.7
    Scénario: Dire que les LP sont inconnus plutôt que d'inventer un chiffre
      Étant donné que "Zephyr#EUW" a enchaîné 2 parties "Solo/Duo" sans que son rang soit relevé entre les deux
      Quand j'ouvre la liste de mes parties
      Alors la partie n° 1 affiche les LP "LP inconnus"
      Et la partie n° 2 affiche les LP "LP inconnus"

  Règle: Les parties vont de la plus récente à la plus ancienne, 10 à la fois

    @US-1.7
    Scénario: Voir les parties suivantes
      Étant donné que "Zephyr#EUW" a joué 13 parties "Normale"
      Quand j'ouvre la liste de mes parties
      Alors 10 parties sont listées, de la plus récente à la plus ancienne
      Et je peux en voir plus
      Quand je demande les parties suivantes
      Alors 13 parties sont listées, de la plus récente à la plus ancienne
      Et je ne peux pas en voir plus

    @US-1.7
    Plan du scénario: Filtrer par mode de jeu
      Étant donné que "Zephyr#EUW" a joué une partie "Solo/Duo", une "Flex" et une "Normale"
      Quand j'ouvre la liste de mes parties en "<filtre>"
      Alors les modes des parties listées sont "<modes>"

      Exemples:
        | filtre   | modes                   |
        | Toutes   | Normale, Flex, Solo/Duo |
        | Solo/Duo | Solo/Duo                |
        | Flex     | Flex                    |
        | Normale  | Normale                 |

    @US-1.7
    Scénario: N'avoir aucune partie
      Étant donné que "Zephyr#EUW" n'a joué aucune partie
      Quand j'ouvre la liste de mes parties
      Alors 0 parties sont listées, de la plus récente à la plus ancienne

  Règle: Les parties enregistrées sans leur détail sont complétées à l'affichage

    @US-1.7
    Scénario: Compléter une ancienne partie
      Étant donné qu'une partie de "Zephyr#EUW" a été enregistrée sans son détail
      Quand j'ouvre la liste de mes parties
      Alors la partie n° 1 affiche son détail

    @US-1.7
    Scénario: Montrer quand même la partie si le service Riot ne répond pas
      Étant donné qu'une partie de "Zephyr#EUW" a été enregistrée sans son détail
      Et que le service Riot est indisponible
      Quand j'ouvre la liste de mes parties
      Alors la partie n° 1 affiche le résultat "Victoire"
      Et la liste dit que des détails manquent
