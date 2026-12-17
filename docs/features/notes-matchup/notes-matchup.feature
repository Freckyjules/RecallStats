# language: fr
Fonctionnalité: Notes de matchup
  Pour ne pas refaire les mêmes erreurs,
  j'écris après une partie ce qu'il faut retenir sur le matchup,
  et je retrouve ces notes la prochaine fois que je le joue.
  Je peux aussi consulter un matchup hors partie et y ajouter des notes libres, datées du jour.
  Une note est rattachée à un matchup (mon champion contre le champion adverse, dans un rôle)
  et à un compte : celui qui a joué la partie, ou le compte suivi pour une note libre.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: À la fin d'une partie, l'application propose d'écrire une note sur le matchup

    @US-3.1 @smoke
    Scénario: Écrire une note à la fin de la partie
      Étant donné que "Zephyr#EUW" vient de perdre une partie "Solo/Duo" le 11/12/2026 avec "Ahri" contre "Zed" en "Mid"
      Quand j'écris la note "Garder le flash pour son ult" et que je la valide
      Alors la note "Garder le flash pour son ult" est enregistrée pour le matchup "Ahri vs Zed" en "Mid"

    @US-3.1
    Scénario: Ignorer la proposition de note
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand j'appuie sur "Ignorer"
      Alors aucune note n'est enregistrée pour le matchup "Ahri vs Zed" en "Mid"

    @US-3.1
    Plan du scénario: Ne pas proposer de note pour un mode sans matchup de lane
      Étant donné que "Zephyr#EUW" joue une partie "<mode>" avec "Ahri"
      Quand la partie se termine
      Alors l'application ne propose pas d'écrire une note

      Exemples:
        | mode  |
        | ARAM  |
        | Arena |

  Règle: Une note est un texte libre de 500 caractères maximum

    @US-3.1
    Scénario: Afficher le nombre de caractères restants
      Étant donné que la proposition de note est affichée
      Quand j'écris une note de 120 caractères
      Alors le compteur affiche "120 / 500"

    @US-3.1
    Scénario: Empêcher de dépasser 500 caractères
      Étant donné que la proposition de note est affichée
      Quand j'essaie d'écrire une note de 510 caractères
      Alors la note contient 500 caractères
      Et le compteur affiche "500 / 500"

  Règle: Une note vide n'est pas enregistrée

    @US-3.1
    Scénario: Valider une note vide
      Étant donné que "Zephyr#EUW" vient de terminer une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand je valide la note sans rien écrire
      Alors aucune note n'est enregistrée pour le matchup "Ahri vs Zed" en "Mid"

  Règle: Chaque partie a sa propre note, datée, avec le résultat ; les plus récentes en premier

    @US-3.1
    Scénario: Lister les notes d'un matchup de la plus récente à la plus ancienne
      Étant donné que les notes suivantes existent pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid" :
        | date       | résultat | note                         |
        | 05/12/2026 | Victoire | Le punir quand il rate son W |
        | 11/12/2026 | Défaite  | Garder le flash pour son ult |
      Quand j'ouvre les notes du matchup "Ahri vs Zed" en "Mid"
      Alors les notes sont affichées dans cet ordre :
        | entête                | note                         |
        | 11/12/2026 · Défaite  | Garder le flash pour son ult |
        | 05/12/2026 · Victoire | Le punir quand il rate son W |

  Règle: Une note est rattachée au matchup dans un rôle précis

    @US-3.1
    Scénario: Ne pas mélanger les notes d'un même matchup dans deux rôles
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Quand j'ouvre les notes du matchup "Ahri vs Zed" en "Top"
      Alors la note "Garder le flash pour son ult" n'est pas affichée

  Règle: Une note est rattachée au compte qui a joué la partie

    @US-3.1
    Scénario: Ne pas retrouver les notes d'un autre compte
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et que le compte suivi devient "Nova#EUW" sur le serveur "EUW"
      Quand j'ouvre les notes du matchup "Ahri vs Zed" en "Mid"
      Alors la note "Garder le flash pour son ult" n'est pas affichée

    @US-3.1
    Scénario: Retrouver ses notes en revenant à son compte
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et que le compte suivi est redevenu "Zephyr#EUW" après avoir suivi "Nova#EUW"
      Quand j'ouvre les notes du matchup "Ahri vs Zed" en "Mid"
      Alors la note "Garder le flash pour son ult" est affichée

  Règle: Une note peut être modifiée ou supprimée, la suppression demande une confirmation

    @US-3.1
    Scénario: Modifier une note
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Quand je remplace cette note par "Garder le flash ET le Zhonya pour son ult"
      Alors la note "Garder le flash ET le Zhonya pour son ult" est affichée
      Et la note "Garder le flash pour son ult" n'est plus affichée

    @US-3.1
    Scénario: Demander une confirmation avant de supprimer une note
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Quand je demande la suppression de cette note
      Alors le message "Supprimer cette note ?" est affiché

    @US-3.1
    Scénario: Supprimer une note après confirmation
      Étant donné que la suppression de la note "Garder le flash pour son ult" est demandée
      Quand je confirme la suppression
      Alors la note "Garder le flash pour son ult" n'est plus affichée

    @US-3.1
    Scénario: Garder la note quand la suppression est annulée
      Étant donné que la suppression de la note "Garder le flash pour son ult" est demandée
      Quand j'annule la suppression
      Alors la note "Garder le flash pour son ult" est affichée

  Règle: Pendant la partie, les notes du matchup s'affichent sur l'écran « Partie en cours » dès que le matchup est connu

    @US-3.2 @smoke
    Scénario: Afficher les notes du matchup au lancement de la partie
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid", écrite le 11/12/2026 après une défaite
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors l'écran "Partie en cours" affiche la note "Garder le flash pour son ult"
      Et la note est précédée de "11/12/2026 · Défaite"

  Règle: Seules les 5 notes les plus récentes sont affichées, les suivantes 5 par 5

    @US-3.7
    Scénario: Afficher les 5 notes les plus récentes
      Étant donné que les notes suivantes existent pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid" :
        | date       | résultat | note                         |
        | 01/12/2026 | Défaite  | Ne pas push sans vision      |
        | 03/12/2026 | Victoire | Garder une balise au bush    |
        | 05/12/2026 | Victoire | Le punir quand il rate son W |
        | 07/12/2026 | Défaite  | Prendre Sandales de Mercure  |
        | 08/12/2026 | Victoire | Prendre Zhonya en 2e objet   |
        | 11/12/2026 | Défaite  | Garder le flash pour son ult |
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors l'écran "Partie en cours" affiche les notes dans cet ordre :
        | note                         |
        | Garder le flash pour son ult |
        | Prendre Zhonya en 2e objet   |
        | Prendre Sandales de Mercure  |
        | Le punir quand il rate son W |
        | Garder une balise au bush    |
      Et la note "Ne pas push sans vision" n'est pas affichée
      Et le bouton "Voir 5 de plus" est proposé

    @US-3.7
    Scénario: Voir les notes suivantes du matchup pendant la partie
      Étant donné que 7 notes existent pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et que "Zephyr#EUW" joue une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand j'appuie sur "Voir 5 de plus"
      Alors les 7 notes du matchup sont affichées

  Règle: Sans note sur le matchup, un message l'indique

    @US-3.2
    Scénario: Indiquer qu'il n'y a aucune note sur le matchup
      Étant donné qu'aucune note n'existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors le message "Aucune note sur ce matchup" est affiché

  Règle: Les notes suivent le changement d'adversaire

    @US-3.2
    Scénario: Afficher les notes du nouveau matchup après avoir corrigé l'adversaire
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et qu'une note "Esquiver son E" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Garen" en "Mid"
      Et que le matchup affiché est "Ahri vs Zed"
      Quand je choisis "Garen" comme adversaire
      Alors l'écran "Partie en cours" affiche la note "Esquiver son E"
      Et la note "Garder le flash pour son ult" n'est plus affichée

  Règle: Pendant la partie, les notes sont en lecture seule

    @US-3.2
    Scénario: Ne pas pouvoir modifier une note pendant la partie
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et que "Zephyr#EUW" joue une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Quand j'ouvre l'écran "Partie en cours"
      Alors la note "Garder le flash pour son ult" ne peut être ni modifiée ni supprimée
      Et aucune nouvelle note ne peut être écrite

  Règle: Aucune note n'est affichée pour un mode sans matchup de lane

    @US-3.2
    Scénario: Ne pas afficher de notes en ARAM
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Quand "Zephyr#EUW" lance une partie "ARAM" avec "Ahri"
      Alors le message "Mode non pris en charge" est affiché
      Et aucune note n'est affichée

  Règle: Depuis la page de préparation, je choisis un matchup : mon champion, le champion adverse et le rôle

    @US-3.3 @smoke
    Scénario: Ouvrir la page d'un matchup hors partie
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Quand je choisis le matchup "Ahri" contre "Zed" en "Mid" depuis la page de préparation
      Alors la page du matchup "Ahri vs Zed" en "Mid" est affichée
      Et le texte "Mon historique : 5 parties, 60,0 %" est affiché

    @US-3.3
    Scénario: Trouver un champion par son nom
      Quand je tape "ah" dans la recherche de champion
      Alors "Ahri" est proposé

    @US-3.3
    Scénario: Choisir un matchup miroir
      Quand je choisis le matchup "Ahri" contre "Ahri" en "Mid" depuis la page de préparation
      Alors la page du matchup "Ahri vs Ahri" en "Mid" est affichée

    @US-3.3
    Scénario: Signaler un matchup jamais joué
      Étant donné que "Zephyr#EUW" n'a jamais joué "Ahri" contre "Zed" en "Mid"
      Quand je choisis le matchup "Ahri" contre "Zed" en "Mid" depuis la page de préparation
      Alors le texte "Premier matchup contre Zed" est affiché

  Règle: La page du matchup affiche toutes ses notes, de la plus récente à la plus ancienne

    @US-3.3
    Scénario: Afficher toutes les notes du matchup
      Étant donné que les notes suivantes existent pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid" :
        | date       | résultat | note                         |
        | 01/12/2026 | Défaite  | Ne pas push sans vision      |
        | 05/12/2026 | Victoire | Le punir quand il rate son W |
        | 08/12/2026 | Victoire | Prendre Zhonya en 2e objet   |
        | 11/12/2026 | Défaite  | Garder le flash pour son ult |
      Quand je choisis le matchup "Ahri" contre "Zed" en "Mid" depuis la page de préparation
      Alors les notes sont affichées dans cet ordre :
        | note                         |
        | Garder le flash pour son ult |
        | Prendre Zhonya en 2e objet   |
        | Le punir quand il rate son W |
        | Ne pas push sans vision      |

  Règle: Une note libre est rattachée à la date du jour, pas à une partie

    @US-3.3
    Scénario: Ajouter une note libre sur un matchup
      Étant donné que nous sommes le 12/12/2026
      Et que la page du matchup "Ahri vs Zed" en "Mid" est affichée
      Quand j'ajoute la note libre "Jouer safe avant son niveau 6"
      Alors la note "Jouer safe avant son niveau 6" est enregistrée pour le matchup "Ahri vs Zed" en "Mid"
      Et la note est précédée de "12/12/2026 · Note libre"

    @US-3.3
    Scénario: Ne pas enregistrer une note libre vide
      Étant donné que la page du matchup "Ahri vs Zed" en "Mid" est affichée
      Quand j'ajoute une note libre sans rien écrire
      Alors aucune note n'est enregistrée pour le matchup "Ahri vs Zed" en "Mid"

    @US-3.3
    Scénario: Limiter une note libre à 500 caractères
      Étant donné que la page du matchup "Ahri vs Zed" en "Mid" est affichée
      Quand j'essaie d'écrire une note libre de 510 caractères
      Alors la note contient 500 caractères
      Et le compteur affiche "500 / 500"

  Règle: Sur la page du matchup, toutes les notes peuvent être modifiées ou supprimées, y compris les notes de partie

    @US-3.3
    Scénario: Modifier une note de partie depuis la page du matchup
      Étant donné qu'une note "Garder le flash pour son ult" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid", écrite le 11/12/2026 après une défaite
      Et que la page du matchup "Ahri vs Zed" en "Mid" est affichée
      Quand je remplace cette note par "Garder le flash ET le Zhonya pour son ult"
      Alors la note "Garder le flash ET le Zhonya pour son ult" est affichée
      Et la note est précédée de "11/12/2026 · Défaite"

    @US-3.3
    Scénario: Supprimer une note libre après confirmation
      Étant donné qu'une note libre "Jouer safe avant son niveau 6" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et que la suppression de cette note est demandée depuis la page du matchup
      Quand je confirme la suppression
      Alors la note "Jouer safe avant son niveau 6" n'est plus affichée

  Règle: Les notes libres s'affichent aussi pendant la partie, triées par date avec les notes de partie

    @US-3.3
    Scénario: Mélanger notes libres et notes de partie pendant la partie
      Étant donné que les notes suivantes existent pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid" :
        | date       | résultat   | note                          |
        | 05/12/2026 | Victoire   | Le punir quand il rate son W  |
        | 11/12/2026 | Défaite    | Garder le flash pour son ult  |
        | 12/12/2026 | Note libre | Jouer safe avant son niveau 6 |
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors l'écran "Partie en cours" affiche les notes dans cet ordre :
        | note                          |
        | Jouer safe avant son niveau 6 |
        | Garder le flash pour son ult  |
        | Le punir quand il rate son W  |

  Règle: La page du matchup affiche les notes du compte suivi uniquement

    @US-3.3
    Scénario: Ne pas afficher les notes libres d'un autre compte
      Étant donné qu'une note libre "Jouer safe avant son niveau 6" existe pour "Zephyr#EUW" sur le matchup "Ahri vs Zed" en "Mid"
      Et que le compte suivi devient "Nova#EUW" sur le serveur "EUW"
      Quand je choisis le matchup "Ahri" contre "Zed" en "Mid" depuis la page de préparation
      Alors la note "Jouer safe avant son niveau 6" n'est pas affichée

  Règle: La page d'un matchup fait le bilan de mes parties contre ce champion

    @US-3.6 @smoke
    Scénario: Faire le bilan de mes parties sur le matchup
      Étant donné que "Zephyr#EUW" a joué les parties suivantes sur le matchup "Ahri vs Zed" en "Mid" :
        | date       | résultat | score      | CS  | CS adversaire |
        | 01/12/2026 | Victoire | 8 / 2 / 6  | 210 | 200           |
        | 02/12/2026 | Défaite  | 3 / 6 / 4  | 180 | 195           |
        | 03/12/2026 | Victoire | 7 / 2 / 11 | 220 | 200           |
      Quand j'ouvre la page du matchup "Ahri vs Zed" en "Mid"
      Alors le bilan affiche "3 parties", "67 %", "2 V · 1 D", "6,0 / 3,3 / 7,0" et "+5"

    @US-3.6
    Plan du scénario: Colorer le taux de victoires
      Étant donné que "Zephyr#EUW" a gagné <victoires> parties sur <parties> sur le matchup "Ahri vs Zed" en "Mid"
      Quand j'ouvre la page du matchup "Ahri vs Zed" en "Mid"
      Alors le taux de victoires "<taux>" est en <couleur>

      Exemples:
        | victoires | parties | taux | couleur |
        | 2         | 4       | 50 % | orange  |
        | 3         | 5       | 60 % | vert    |
        | 2         | 5       | 40 % | rouge   |

    @US-3.6
    Scénario: Retrouver le même bilan pendant la partie
      Étant donné que "Zephyr#EUW" a gagné 2 parties sur 3 sur le matchup "Ahri vs Zed" en "Mid"
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors l'écran "Partie en cours" affiche le bilan "3 parties", "67 %" et "2 V · 1 D"

  Règle: La page d'un matchup reprend mes moyennes de débrief et mes notes, points clés compris

    @US-3.7
    Scénario: Voir mes moyennes de débrief sur la page du matchup
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | Engagements |
        | 28/11/2026 | Victoire | 4           |
        | 04/12/2026 | Défaite  | 2           |
      Quand j'ouvre la page du matchup "Mordekaiser vs Teemo" en "Top"
      Alors l'historique du matchup affiche "2 débriefs · 1 victoire · 1 défaite"
      Et l'historique du matchup affiche "Engagements" à "3,0"

    @US-3.7
    Scénario: Lire le point clé d'un débrief avec le score de la partie et le plaisir de jeu
      Étant donné que les débriefs suivants sont enregistrés pour le matchup "Mordekaiser vs Teemo" en "Top" :
        | date       | résultat | score     | point clé                   | Plaisir de jeu |
        | 04/12/2026 | Défaite  | 2 / 8 / 4 | Acheter des balises         | Non noté       |
        | 12/12/2026 | Victoire | 7 / 3 / 9 | Attendre la 6 pour l'all-in | 4              |
      Quand j'ouvre la page du matchup "Mordekaiser vs Teemo" en "Top"
      Alors les notes du matchup sont, dans cet ordre :
        | entête                            | note                        | plaisir de jeu       |
        | 12/12/2026 · Victoire · 7 / 3 / 9 | Attendre la 6 pour l'all-in | Plaisir de jeu 4 / 5 |
        | 04/12/2026 · Défaite · 2 / 8 / 4  | Acheter des balises         |                      |
