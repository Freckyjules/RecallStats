# language: fr
Fonctionnalité: Statistiques du joueur
  Pour savoir où j'en suis,
  je consulte le rang, les LP, les victoires et les défaites de mon compte suivi,
  ainsi que mes résultats par rôle et par champion.
  Le rang et les LP sont toujours ceux du moment ;
  les victoires, les défaites, les stats par rôle et par champion dépendent de la période choisie.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Le rang et les LP sont affichés pour chaque file classée, Solo/Duo en premier

    @US-1.2 @smoke
    Scénario: Afficher le rang et les LP des deux files
      Étant donné que "Zephyr#EUW" est classé "Or II" avec 45 LP en "Solo/Duo"
      Et que "Zephyr#EUW" est classé "Argent I" avec 80 LP en "Flex"
      Quand j'ouvre mes statistiques
      Alors la file "Solo/Duo" affiche "Or II 45 LP"
      Et la file "Flex" affiche "Argent I 80 LP"
      Et la file "Solo/Duo" est affichée avant la file "Flex"

  Règle: Une file sans classement affiche « Non classé »

    @US-1.2
    Scénario: Afficher « Non classé » pour une file jamais jouée
      Étant donné que "Zephyr#EUW" est classé "Or II" avec 45 LP en "Solo/Duo"
      Et que "Zephyr#EUW" n'a pas de classement en "Flex"
      Quand j'ouvre mes statistiques
      Alors la file "Flex" affiche "Non classé"

  Règle: À partir de Master, le rang s'affiche sans division

    @US-1.2
    Plan du scénario: Afficher le rang avec ou sans division
      Étant donné que "Zephyr#EUW" est classé "<palier>" avec <lp> LP en "Solo/Duo"
      Quand j'ouvre mes statistiques
      Alors la file "Solo/Duo" affiche "<affichage>"

      Exemples:
        | palier       | lp  | affichage           |
        | Diamant I    | 75  | Diamant I 75 LP     |
        | Master       | 250 | Master 250 LP       |
        | Grandmaster  | 480 | Grandmaster 480 LP  |
        | Challenger   | 912 | Challenger 912 LP   |

  Règle: Les victoires et les défaites portent sur la période choisie, la saison en cours par défaut

    @US-1.2 @smoke
    Scénario: Afficher les victoires et les défaites de la saison en cours par défaut
      Étant donné que "Zephyr#EUW" a gagné 40 parties et perdu 35 en "Solo/Duo" pendant la saison en cours
      Quand j'ouvre mes statistiques
      Alors la période sélectionnée est "Saison en cours"
      Et la file "Solo/Duo" affiche 40 victoires et 35 défaites

    @US-1.2
    Scénario: Afficher les victoires et les défaites des 30 derniers jours
      Étant donné que "Zephyr#EUW" a gagné 12 parties et perdu 8 en "Solo/Duo" pendant les 30 derniers jours
      Quand je choisis la période "30 derniers jours"
      Alors la file "Solo/Duo" affiche 12 victoires et 8 défaites

    @US-1.2
    Scénario: Afficher les victoires et les défaites entre deux dates
      Étant donné que "Zephyr#EUW" a gagné 5 parties et perdu 3 en "Solo/Duo" entre le 01/11/2026 et le 15/11/2026
      Quand je choisis une période du 01/11/2026 au 15/11/2026
      Alors la file "Solo/Duo" affiche 5 victoires et 3 défaites

    @US-1.2
    Scénario: Refuser une période dont la date de fin précède la date de début
      Quand je choisis une période du 15/11/2026 au 01/11/2026
      Alors le message "La date de fin doit être après la date de début" est affiché

    @US-1.2
    Scénario: Indiquer qu'aucune partie n'a été jouée sur la période
      Étant donné que "Zephyr#EUW" n'a joué aucune partie en "Flex" pendant les 30 derniers jours
      Quand je choisis la période "30 derniers jours"
      Alors la file "Flex" affiche "Aucune partie sur cette période"

  Règle: Le pourcentage de victoires est arrondi à un chiffre après la virgule

    @US-1.2
    Plan du scénario: Afficher le pourcentage de victoires arrondi
      Étant donné que "Zephyr#EUW" a gagné <victoires> parties et perdu <defaites> en "Solo/Duo" pendant la saison en cours
      Quand j'ouvre mes statistiques
      Alors la file "Solo/Duo" affiche un pourcentage de victoires de "<pourcentage>"

      Exemples:
        | victoires | defaites | pourcentage |
        | 12        | 8        | 60,0 %      |
        | 2         | 1        | 66,7 %      |
        | 1         | 2        | 33,3 %      |
        | 10        | 0        | 100,0 %     |

  Règle: Les statistiques se mettent à jour au lancement, après chaque partie et à la demande

    @US-1.2
    Scénario: Mettre à jour les statistiques au lancement
      Étant donné que "Zephyr#EUW" est passé "Or I" avec 10 LP en "Solo/Duo" depuis la dernière ouverture
      Quand je relance l'application
      Alors la file "Solo/Duo" affiche "Or I 10 LP"

    @US-1.2
    Scénario: Mettre à jour les statistiques après une partie
      Étant donné que "Zephyr#EUW" a gagné 40 parties et perdu 35 en "Solo/Duo" pendant la saison en cours
      Quand je termine une partie classée "Solo/Duo" par une victoire
      Alors la file "Solo/Duo" affiche 41 victoires et 35 défaites

    @US-1.2
    Scénario: Mettre à jour les statistiques avec le bouton Actualiser
      Étant donné que "Zephyr#EUW" est passé "Or I" avec 10 LP en "Solo/Duo" depuis le dernier affichage
      Quand j'appuie sur "Actualiser"
      Alors la file "Solo/Duo" affiche "Or I 10 LP"

  Règle: Si la mise à jour échoue, les dernières statistiques connues restent affichées

    @US-1.2
    Scénario: Garder les dernières statistiques quand la mise à jour échoue
      Étant donné que la file "Solo/Duo" affiche "Or II 45 LP", mis à jour il y a 2 heures
      Et que le service Riot est indisponible
      Quand j'appuie sur "Actualiser"
      Alors la file "Solo/Duo" affiche toujours "Or II 45 LP"
      Et le message "La mise à jour a échoué" est affiché à côté du bouton "Actualiser"
      Et le texte "Dernière mise à jour : il y a 2 h" est affiché

    @US-1.2
    Scénario: Prévenir quand aucune statistique n'a jamais pu être chargée
      Étant donné qu'aucune statistique de "Zephyr#EUW" n'a encore été chargée
      Et que le service Riot est indisponible
      Quand j'ouvre mes statistiques
      Alors le message "Service Riot indisponible, réessayez dans quelques instants" est affiché

  Règle: Chaque rôle affiche le nombre de parties jouées et le pourcentage de victoires

    @US-1.3 @smoke
    Scénario: Afficher le nombre de parties et le pourcentage de victoires d'un rôle
      Étant donné que "Zephyr#EUW" a joué 20 parties en "Mid" dont 12 victoires en "Solo/Duo" pendant la saison en cours
      Quand j'ouvre mes statistiques par rôle
      Alors le rôle "Mid" affiche 20 parties et un pourcentage de victoires de "60,0 %"

  Règle: Les cinq rôles sont toujours affichés, de Top à Support

    @US-1.3
    Scénario: Afficher les rôles dans l'ordre de la carte
      Quand j'ouvre mes statistiques par rôle
      Alors les rôles sont affichés dans l'ordre "Top, Jungle, Mid, ADC, Support"

    @US-1.3
    Scénario: Afficher « 0 partie » sans pourcentage pour un rôle non joué sur la période
      Étant donné que "Zephyr#EUW" n'a joué aucune partie en "Jungle" en "Solo/Duo" pendant la saison en cours
      Quand j'ouvre mes statistiques par rôle
      Alors le rôle "Jungle" affiche "0 partie" et "-- %"

  Règle: Une partie compte pour le rôle joué au lancement de la partie, après les échanges de rôle

    @US-1.3
    Scénario: Compter la partie pour le rôle obtenu après un échange
      Étant donné que "Zephyr#EUW" a demandé le rôle "Top" mais a joué "Mid" dans une partie gagnée en "Solo/Duo"
      Quand j'ouvre mes statistiques par rôle
      Alors la partie est comptée pour le rôle "Mid"
      Et la partie n'est pas comptée pour le rôle "Top"

  Règle: Les remakes ne sont pas comptés

    @US-1.3
    Scénario: Ignorer une partie annulée en remake
      Étant donné que "Zephyr#EUW" a joué 20 parties en "Mid" dont 12 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué une partie en "Mid" annulée en remake
      Quand j'ouvre mes statistiques par rôle
      Alors le rôle "Mid" affiche 20 parties et un pourcentage de victoires de "60,0 %"

  Règle: Les stats par rôle portent sur le type de partie choisi, Solo/Duo par défaut

    @US-1.3
    Scénario: Afficher les stats par rôle en Solo/Duo par défaut
      Quand j'ouvre mes statistiques par rôle
      Alors le type de partie sélectionné est "Solo/Duo"

    @US-1.3
    Plan du scénario: Afficher les stats par rôle d'un type de partie
      Étant donné que "Zephyr#EUW" a joué <parties> parties en "Support" dont <victoires> victoires en "<type>" pendant la saison en cours
      Quand je choisis le type de partie "<type>"
      Alors le rôle "Support" affiche <parties> parties et un pourcentage de victoires de "<pourcentage>"

      Exemples:
        | type     | parties | victoires | pourcentage |
        | Solo/Duo | 10      | 6         | 60,0 %      |
        | Flex     | 4       | 1         | 25,0 %      |
        | Normale  | 8       | 5         | 62,5 %      |

    @US-1.8
    Scénario: Compter tous les types de partie ensemble
      Étant donné que "Zephyr#EUW" a joué 10 parties en "Mid" dont 6 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 4 parties en "Mid" dont 1 victoires en "Flex" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 6 parties en "Mid" dont 5 victoires en "Normale" pendant la saison en cours
      Quand je choisis le type de partie "Toutes"
      Alors le rôle "Mid" affiche 20 parties et un pourcentage de victoires de "60,0 %"

  Règle: Les stats par rôle suivent la période choisie

    @US-1.3
    Scénario: Afficher les stats par rôle des 30 derniers jours
      Étant donné que "Zephyr#EUW" a joué 6 parties en "Mid" dont 3 victoires en "Solo/Duo" pendant les 30 derniers jours
      Quand je choisis la période "30 derniers jours"
      Alors le rôle "Mid" affiche 6 parties et un pourcentage de victoires de "50,0 %"

  Règle: Mes champions sont triés du plus joué au moins joué, avec leurs parties, victoires, défaites et pourcentage de victoires

    @US-1.10 @smoke
    Scénario: Voir mes champions les plus joués
      Étant donné que "Zephyr#EUW" a joué 6 parties avec "Ahri" dont 4 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 10 parties avec "Zed" dont 5 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 3 parties avec "Lux" dont 3 victoires en "Solo/Duo" pendant la saison en cours
      Quand j'ouvre mes champions
      Alors mes champions sont, dans cet ordre :
        | champion | parties | victoires | défaites | pourcentage |
        | Zed      | 10      | 5         | 5        | 50,0 %      |
        | Ahri     | 6       | 4         | 2        | 66,7 %      |
        | Lux      | 3       | 3         | 0        | 100,0 %     |

    @US-1.10
    Scénario: Départager deux champions joués autant de fois
      Étant donné que "Zephyr#EUW" a joué 4 parties avec "Ahri" dont 1 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 4 parties avec "Zed" dont 3 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 4 parties avec "Annie" dont 3 victoires en "Solo/Duo" pendant la saison en cours
      Quand j'ouvre mes champions
      Alors mes champions sont affichés dans l'ordre "Annie, Zed, Ahri"

  Règle: Les remakes ne sont pas comptés dans mes champions

    @US-1.10
    Scénario: Ignorer un remake dans mes champions
      Étant donné que "Zephyr#EUW" a joué 3 parties avec "Ahri" dont 2 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué une partie avec "Ahri" annulée en remake
      Quand j'ouvre mes champions
      Alors le champion "Ahri" affiche 3 parties et un pourcentage de victoires de "66,7 %"

  Règle: Mes champions portent sur le type de partie choisi, Solo/Duo par défaut

    @US-1.10
    Scénario: Afficher mes champions en Solo/Duo par défaut
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" dont 3 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 2 parties avec "Ahri" dont 2 victoires en "Flex" pendant la saison en cours
      Quand j'ouvre mes champions
      Alors le champion "Ahri" affiche 5 parties et un pourcentage de victoires de "60,0 %"

    @US-1.10
    Scénario: Compter tous les types de partie dans mes champions
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" dont 3 victoires en "Solo/Duo" pendant la saison en cours
      Et que "Zephyr#EUW" a joué 2 parties avec "Ahri" dont 2 victoires en "Flex" pendant la saison en cours
      Quand j'ouvre mes champions en "Toutes"
      Alors le champion "Ahri" affiche 7 parties et un pourcentage de victoires de "71,4 %"

  Règle: Mes champions suivent la période choisie

    @US-1.10
    Scénario: Afficher mes champions des 30 derniers jours
      Étant donné que "Zephyr#EUW" a joué 4 parties avec "Ahri" dont 3 victoires en "Solo/Duo" pendant les 30 derniers jours
      Quand je choisis la période "30 derniers jours"
      Alors le champion "Ahri" affiche 4 parties et un pourcentage de victoires de "75,0 %"

  Règle: L'évolution du rang est tracée pour une file à la fois, Solo/Duo par défaut

    @US-1.4
    Scénario: Afficher l'évolution du rang en Solo/Duo par défaut
      Quand j'ouvre l'évolution de mon rang
      Alors la file sélectionnée pour l'évolution est "Solo/Duo"

    @US-1.4
    Scénario: Afficher l'évolution du rang en Flex
      Étant donné que l'historique de "Zephyr#EUW" en "Flex" contient les parties suivantes :
        | date       | résultat | champion | rang     | lp |
        | 01/12/2026 | Victoire | Ahri     | Argent I | 80 |
        | 02/12/2026 | Défaite  | Ahri     | Argent I | 62 |
      Quand je choisis la file "Flex" pour l'évolution
      Alors la courbe affiche 2 points
      Et le dernier point correspond à "Argent I 62 LP"

  Règle: L'évolution s'affiche par partie par défaut ; par jour, on retient le rang en fin de journée

    @US-1.4 @smoke
    Scénario: Afficher un point par partie par défaut
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 01/12/2026 | Victoire | Ahri     | Or II | 63 |
        | 01/12/2026 | Défaite  | Viktor   | Or II | 47 |
      Quand j'ouvre l'évolution de mon rang
      Alors l'affichage sélectionné est "Par partie"
      Et la courbe affiche 3 points

    @US-1.4
    Scénario: Afficher un point par jour avec le rang de fin de journée
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 01/12/2026 | Victoire | Ahri     | Or II | 63 |
        | 01/12/2026 | Défaite  | Viktor   | Or II | 47 |
      Quand je choisis l'affichage "Par jour"
      Alors la courbe affiche 1 point
      Et le point du 01/12/2026 correspond à "Or II 47 LP"

  Règle: La courbe est continue d'une division à l'autre, avec les paliers et divisions sur l'axe

    @US-1.4
    Scénario: Placer une montée de division au-dessus de la division précédente
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang   | lp |
        | 01/12/2026 | Victoire | Ahri     | Or III | 90 |
        | 01/12/2026 | Victoire | Ahri     | Or II  | 10 |
      Quand j'ouvre l'évolution de mon rang
      Alors le point "Or II 10 LP" est plus haut que le point "Or III 90 LP"
      Et l'axe affiche les divisions "Or III" et "Or II"

  Règle: L'évolution suit la période choisie

    @US-1.4
    Scénario: Afficher l'évolution des 30 derniers jours
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient une partie il y a 40 jours et 5 parties pendant les 30 derniers jours
      Quand je choisis la période "30 derniers jours"
      Alors la courbe affiche 5 points

  Règle: En affichage par jour, un jour sans partie garde le rang de la veille

    @US-1.4
    Scénario: Garder le rang à plat les jours sans partie, puis monter le jour joué
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 04/12/2026 | Victoire | Ahri     | Or II | 63 |
      Quand je choisis l'affichage "Par jour"
      Alors la courbe affiche 4 points
      Et le point du 03/12/2026 correspond à "Or II 45 LP"
      Et le point du 04/12/2026 correspond à "Or II 63 LP"

    @US-1.4
    Scénario: Signaler un jour sans partie au survol
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 03/12/2026 | Victoire | Ahri     | Or II | 63 |
      Quand je choisis l'affichage "Par jour"
      Et je survole le point du 02/12/2026
      Alors le détail affiche "02/12/2026", "Or II 45 LP" et "Pas de partie"

  Règle: Sous la courbe, chaque jour joué a sa bande, à son nom

    @US-1.4
    Scénario: Regrouper sous une bande les parties d'un même jour
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 01/12/2026 | Victoire | Ahri     | Or II | 63 |
        | 03/12/2026 | Défaite  | Viktor   | Or II | 47 |
      Quand j'ouvre l'évolution de mon rang
      Alors la courbe affiche 3 points
      Et sous la courbe, les jours sont "mar 1" et "jeu 3"

  Règle: Le rang de chaque joueur suivi est relevé toutes les 5 minutes, même application fermée

    @US-1.5 @smoke
    Scénario: Relever chaque partie jouée application fermée
      Étant donné que l'application enregistre le rang de "Zephyr#EUW" depuis le 11/12/2026
      Et que l'application est fermée
      Quand "Zephyr#EUW" enchaîne les parties suivantes en "Solo/Duo" :
        | résultat | champion | rang  | lp |
        | Victoire | Ahri     | Or II | 63 |
        | Défaite  | Viktor   | Or II | 47 |
      Et que j'ouvre l'évolution de mon rang
      Alors la courbe affiche 3 points
      Et le dernier point correspond à "Or II 47 LP"

    @US-1.5
    Scénario: Relever le rang d'un joueur suivi qui n'est pas affiché
      Étant donné que l'application enregistre le rang de "Zephyr#EUW" depuis le 11/12/2026
      Et que le compte suivi est "Nova#EUW" sur le serveur "EUW"
      Quand "Zephyr#EUW" enchaîne les parties suivantes en "Solo/Duo" :
        | résultat | champion | rang  | lp |
        | Victoire | Ahri     | Or II | 63 |
      Et que je déclare le Riot ID "Zephyr#EUW" sur le serveur "EUW"
      Et que j'ouvre l'évolution de mon rang
      Alors la courbe affiche 2 points

    @US-1.5
    Scénario: Garder mon historique quand Riot change l'identifiant de mon compte
      Étant donné que l'application enregistre le rang de "Zephyr#EUW" depuis le 11/12/2026
      Et que Riot a changé l'identifiant interne de "Zephyr#EUW"
      Quand "Zephyr#EUW" enchaîne les parties suivantes en "Solo/Duo" :
        | résultat | champion | rang  | lp |
        | Victoire | Ahri     | Or II | 63 |
      Et que j'ouvre l'évolution de mon rang
      Alors la courbe affiche 2 points

    @US-1.5
    Scénario: Reprendre les relevés après une panne du service Riot
      Étant donné que l'application enregistre le rang de "Zephyr#EUW" depuis le 11/12/2026
      Et que l'application est fermée
      Et que le service Riot a été indisponible pendant 15 minutes
      Quand "Zephyr#EUW" enchaîne les parties suivantes en "Solo/Duo" :
        | résultat | champion | rang  | lp |
        | Victoire | Ahri     | Or II | 63 |
      Et que j'ouvre l'évolution de mon rang
      Alors la courbe affiche 2 points

  Règle: Le survol d'un point affiche son détail

    @US-1.4
    Scénario: Afficher le détail d'un point en affichage par partie
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 01/12/2026 | Victoire | Ahri     | Or II | 63 |
      Quand je survole le point du 01/12/2026 à "Or II 63 LP"
      Alors le détail affiche "01/12/2026", "Or II 63 LP", "+18 LP", "Victoire" et "Ahri"

    @US-1.4
    Scénario: Afficher le détail d'un point en affichage par jour
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient les parties suivantes :
        | date       | résultat | champion | rang  | lp |
        | 01/12/2026 | Victoire | Ahri     | Or II | 45 |
        | 02/12/2026 | Victoire | Ahri     | Or II | 63 |
        | 02/12/2026 | Défaite  | Viktor   | Or II | 47 |
      Quand je choisis l'affichage "Par jour"
      Et je survole le point du 02/12/2026
      Alors le détail affiche "02/12/2026", "Or II 47 LP" et "+2 LP"

  Règle: Sans au moins deux points sur la période, la courbe n'est pas tracée

    @US-1.4
    Plan du scénario: Prévenir qu'il n'y a pas assez de parties
      Étant donné que l'historique de "Zephyr#EUW" en "Solo/Duo" contient <parties> partie(s) sur la période choisie
      Quand j'ouvre l'évolution de mon rang
      Alors le message "Pas encore assez de parties pour tracer l'évolution" est affiché

      Exemples:
        | parties |
        | 0       |
        | 1       |

    @US-1.4
    Scénario: Voir mon rang actuel même sans courbe
      Étant donné que "Zephyr#EUW" est classé "Or II" avec 45 LP en "Solo/Duo"
      Et que "Zephyr#EUW" n'a pas de classement en "Flex"
      Quand j'ouvre mes statistiques
      Et que j'ouvre l'évolution de mon rang
      Alors le message "Pas encore assez de parties pour tracer l'évolution" est affiché
      Et la file "Solo/Duo" affiche "Or II 45 LP"
      Et la file "Flex" affiche "Non classé"
