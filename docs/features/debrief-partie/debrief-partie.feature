# language: fr
Fonctionnalité: Débrief de partie
  Pour progresser d'une partie à l'autre,
  je fais le débrief de mon matchup dès que la partie se termine :
  je note chaque phase de la partie, j'écris le point clé à retenir,
  et je relis ce que j'avais noté les fois précédentes contre ce champion.
  Un débrief est rattaché à un matchup (mon champion contre le champion adverse, dans un rôle)
  et au compte qui a joué la partie.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: À la fin d'une partie avec un adversaire de lane, l'application ouvre le débrief

    @US-6.1 @smoke
    Scénario: Ouvrir le débrief à la fin de la partie
      Étant donné que "Zephyr#EUW" joue une partie "Solo/Duo" avec "Mordekaiser" contre "Teemo" en "Top"
      Quand la partie se termine
      Alors le débrief "Mordekaiser contre Teemo" s'affiche

    @US-6.1
    Plan du scénario: Ne pas ouvrir de débrief pour un mode sans adversaire de lane
      Étant donné que "Zephyr#EUW" joue une partie "<mode>" avec "Ahri"
      Quand la partie se termine
      Alors aucun débrief ne s'affiche

      Exemples:
        | mode  |
        | ARAM  |
        | Arena |

    @US-6.1
    Scénario: Signaler un débrief qui attend
      Étant donné que le débrief de la partie "Mordekaiser contre Teemo" n'est ni enregistré ni ignoré
      Quand j'ouvre la page "Statistiques"
      Alors l'onglet "Débrief" porte une pastille

  Règle: Le débrief résume la partie

    @US-6.1
    Scénario: Résumer la partie en haut du débrief
      Étant donné que "Zephyr#EUW" vient de terminer la partie suivante :
        | file     | champion    | adversaire | rôle | résultat | durée  | score     | CS  | CS adversaire | LP  |
        | Solo/Duo | Mordekaiser | Teemo      | Top  | Victoire | 27 min | 7 / 3 / 9 | 214 | 200           | +21 |
      Quand le débrief s'affiche
      Alors le résumé affiche "Victoire", "Top", "Solo/Duo", "7 / 3 / 9", "214 CS", "+14", "27 min" et "+21 LP"

  Règle: Le point clé à retenir devient une note du matchup

    @US-6.1 @smoke
    Scénario: Retrouver le point clé dans les notes du matchup
      Étant donné que "Zephyr#EUW" vient de perdre une partie "Solo/Duo" le 11/12/2026 avec "Ahri" contre "Zed" en "Mid"
      Quand j'écris le point clé "Garder le flash pour son ult" et que j'enregistre le débrief
      Alors la note "Garder le flash pour son ult" est enregistrée pour le matchup "Ahri vs Zed" en "Mid"

    @US-6.1
    Scénario: Ignorer le débrief
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand j'appuie sur "Ignorer"
      Alors aucun débrief n'est enregistré pour le matchup "Ahri vs Zed" en "Mid"
      Et aucune note n'est enregistrée pour le matchup "Ahri vs Zed" en "Mid"

    @US-6.1
    Scénario: Ne pas enregistrer un débrief vide
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Et que le débrief ne propose aucune note
      Quand j'enregistre le débrief sans noter de critère ni écrire de point clé
      Alors aucun débrief n'est enregistré pour le matchup "Ahri vs Zed" en "Mid"

  Règle: Chaque phase de la partie se note de 0 à 5, ou reste non notée

    @US-6.2
    Scénario: Présenter les critères par groupe
      Quand le débrief s'affiche
      Alors l'évaluation propose les critères suivants, dans cet ordre :
        | groupe        | critère            |
        | Phase de lane | Début de lane      |
        | Phase de lane | Avant le niveau 6  |
        | Phase de lane | Après le niveau 6  |
        | Phase de lane | Gestion des vagues |
        | Combat        | Engagements        |
        | Combat        | Combats d'équipe   |
        | Fin de partie | Scaling            |
        | Ressenti      | Plaisir de jeu     |

    @US-6.2 @smoke
    Scénario: Noter un critère
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand je note "Engagements" à 4 et que j'enregistre le débrief
      Alors le débrief enregistré pour le matchup "Ahri vs Zed" en "Mid" note "Engagements" à 4

    @US-6.2
    Scénario: Laisser un critère non noté
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand je note "Engagements" à 4 et que j'enregistre le débrief
      Alors le débrief enregistré pour le matchup "Ahri vs Zed" en "Mid" laisse "Plaisir de jeu" non noté

    @US-6.2
    Scénario: Donner 0 exprès
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand je note "Début de lane" à 0 et que j'enregistre le débrief
      Alors le débrief enregistré pour le matchup "Ahri vs Zed" en "Mid" note "Début de lane" à 0

    @US-6.2
    Scénario: Effacer la note d'un critère
      Étant donné que le débrief note "Combats d'équipe" à 3
      Quand j'efface la note de "Combats d'équipe"
      Alors "Combats d'équipe" affiche "Non noté"

  Règle: Les notes sont proposées d'après le déroulé de la partie

    # Chaque phase de lane part de 3 : +1 par kill sur l'adversaire, −1 par mort contre lui,
    # +1 avec au moins 5 CS d'avance à la fin de la phase, −1 avec au moins 5 CS de retard ; la note reste entre 0 et 5.
    @US-6.3
    Plan du scénario: Proposer la note d'une phase de lane
      Étant donné que pendant "<phase>", "Zephyr#EUW" a tué "Teemo" <kills> fois, est mort contre lui <morts> fois et finit avec <écart> CS d'écart
      Quand le débrief s'affiche
      Alors "<phase>" propose <note> avec la raison "<raison>"

      Exemples:
        | phase             | kills | morts | écart | note | raison                                              |
        | Début de lane     | 0     | 0     | 4     | 3    | aucun kill ni mort face à Teemo, 4 CS d'avance      |
        | Avant le niveau 6 | 0     | 1     | 0     | 2    | 1 mort face à Teemo, CS à égalité                   |
        | Après le niveau 6 | 2     | 0     | 14    | 5    | 2 kills sur Teemo, 14 CS d'avance                   |
        | Après le niveau 6 | 0     | 4     | -12   | 0    | 4 morts face à Teemo, 12 CS de retard               |

    @US-6.3
    Plan du scénario: Proposer la note de gestion des vagues d'après l'écart de CS à 15 min
      Étant donné que "Zephyr#EUW" a <écart> CS d'écart avec "Teemo" à 15 min
      Quand le débrief s'affiche
      Alors "Gestion des vagues" propose <note>

      Exemples:
        | écart | note |
        | -25   | 1    |
        | -10   | 2    |
        | 0     | 3    |
        | 10    | 4    |
        | 25    | 5    |

    @US-6.3
    Scénario: Proposer la note d'engagements d'après les duels en un contre un
      Étant donné que "Zephyr#EUW" a tué "Teemo" 2 fois et est mort contre lui 1 fois, sans aide d'un côté comme de l'autre
      Quand le débrief s'affiche
      Alors "Engagements" propose 4 avec la raison "2 kills et 1 mort en un contre un"

    @US-6.3
    Plan du scénario: Proposer la note de combats d'équipe d'après la participation aux kills
      Étant donné que "Zephyr#EUW" a participé à <participation> % des kills de son équipe
      Quand le débrief s'affiche
      Alors "Combats d'équipe" propose <note>

      Exemples:
        | participation | note |
        | 20            | 1    |
        | 40            | 2    |
        | 59            | 3    |
        | 70            | 4    |
        | 80            | 5    |

    @US-6.3
    Scénario: Ne pas proposer de note de scaling avant 30 minutes
      Étant donné que la partie s'est terminée à 27 min
      Quand le débrief s'affiche
      Alors "Scaling" affiche "Non noté" avec la raison "Partie terminée à 27 min : pas de proposition"

    @US-6.3
    Scénario: Proposer la note de scaling d'après les duels après 30 minutes
      Étant donné que la partie a duré 36 min
      Et qu'après 30 min, "Zephyr#EUW" a tué "Teemo" 1 fois sans mourir contre lui
      Quand le débrief s'affiche
      Alors "Scaling" propose 4

    @US-6.3
    Scénario: Ne jamais proposer le plaisir de jeu
      Quand le débrief s'affiche
      Alors "Plaisir de jeu" affiche "Non noté"

    @US-6.3
    Scénario: Garder une proposition à laquelle je ne touche pas
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Et que "Engagements" propose 4
      Quand j'enregistre le débrief
      Alors le débrief enregistré pour le matchup "Ahri vs Zed" en "Mid" note "Engagements" à 4

    @US-6.3
    Scénario: Faire le débrief sans proposition quand le service Riot ne répond pas
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Et que le service Riot ne répond pas
      Quand le débrief s'affiche
      Alors aucun critère n'est proposé
      Et je peux noter les critères et enregistrer le débrief

  Règle: L'historique du matchup donne ma moyenne sur chaque critère noté

    @US-6.4 @smoke
    Scénario: Calculer la moyenne d'un critère sur les débriefs du matchup
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | Engagements |
        | 28/11/2026 | Victoire | 4           |
        | 04/12/2026 | Défaite  | 2           |
        | 12/12/2026 | Victoire | 3           |
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors l'historique du matchup affiche "3 débriefs · 2 victoires · 1 défaite"
      Et l'historique du matchup affiche "Engagements" à "3,0"

    @US-6.4
    Scénario: Ne pas compter les critères non notés dans la moyenne
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | Engagements | Scaling  |
        | 28/11/2026 | Victoire | 3           | 4        |
        | 04/12/2026 | Défaite  | 2           | Non noté |
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors l'historique du matchup affiche "Scaling" à "4,0"

    @US-6.4
    Scénario: Afficher un critère jamais noté
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | Engagements | Scaling  |
        | 04/12/2026 | Défaite  | 3           | Non noté |
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors l'historique du matchup affiche "Scaling" à "--"

    @US-6.4
    Scénario: Ne compter que le matchup exact
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Mid" :
        | date       | résultat | Engagements |
        | 04/12/2026 | Victoire | 5           |
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors l'historique du matchup affiche "Premier débrief sur ce matchup"

  Règle: Les débriefs précédents du matchup se relisent pendant le débrief

    @US-6.5 @smoke
    Scénario: Relire les débriefs précédents, du plus récent au plus ancien
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | score      | point clé                                            | Plaisir de jeu |
        | 28/11/2026 | Victoire | 11 / 2 / 6 | Bottes de Mercure en premier : il ne peut plus kiter | 5              |
        | 12/12/2026 | Victoire | 7 / 3 / 9  | Attendre la 6 pour l'all-in                          | 4              |
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors les débriefs précédents sont, dans cet ordre :
        | en-tête                       | point clé                                            | plaisir de jeu     |
        | 12/12 · Victoire · 7 / 3 / 9  | Attendre la 6 pour l'all-in                          | Plaisir de jeu 4 / 5 |
        | 28/11 · Victoire · 11 / 2 / 6 | Bottes de Mercure en premier : il ne peut plus kiter | Plaisir de jeu 5 / 5 |

    @US-6.5
    Scénario: Ne pas afficher le plaisir de jeu quand il n'est pas noté
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | score     | point clé                   | Plaisir de jeu |
        | 12/12/2026 | Victoire | 7 / 3 / 9 | Attendre la 6 pour l'all-in | Non noté       |
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors le débrief précédent du 12/12 n'affiche pas de plaisir de jeu

    @US-6.5
    Scénario: Annoncer le premier débrief d'un matchup
      Étant donné qu'aucun débrief n'est enregistré pour le matchup "Mordekaiser vs Teemo" en "Top"
      Quand le débrief de la partie "Mordekaiser contre Teemo" en "Top" s'affiche
      Alors les débriefs précédents affichent "Premier débrief sur ce matchup"
