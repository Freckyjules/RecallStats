# language: fr
Fonctionnalité: Objets des meilleurs joueurs par matchup
  Pour apprendre ce qui marche quand je connais mal un matchup,
  je compare mes objets à ceux des spécialistes de mon champion,
  ou à ceux de tous les joueurs Master et plus,
  avec le même affichage que pour les miens.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
    Et que le patch en cours est "16.24"

  Règle: Je choisis entre mes objets, ceux des spécialistes et ceux des joueurs Master et plus

    @US-5.2
    Scénario: Voir mes objets par défaut
      Étant donné que je n'ai jamais choisi quels objets afficher
      Quand j'ouvre le matchup "Ahri vs Zed" en "Mid"
      Alors les objets affichés sont ceux de "Mes objets"

    @US-5.2 @smoke
    Scénario: Voir les objets des spécialistes
      Étant donné que les spécialistes de "Ahri" l'ont jouée contre "Zed" en "Mid" avec ces premiers objets :
        | parties | victoires | 1er objet   | 2e objet          | 3e objet          |
        | 6       | 3         | Malfaisance | Flamme-ombre      | Coiffe de Rabadon |
        | 4       | 3         | Malfaisance | Sablier de Zhonya | Coiffe de Rabadon |
      Et que le matchup "Ahri vs Zed" en "Mid" est ouvert
      Quand je choisis "Spécialistes"
      Alors les enchaînements affichés sont :
        | enchaînement                                        | parties | victoires |
        | Malfaisance > Flamme-ombre > Coiffe de Rabadon      | 60,0 %  | 50,0 %    |
        | Malfaisance > Sablier de Zhonya > Coiffe de Rabadon | 40,0 %  | 75,0 %    |

    @US-5.2
    Plan du scénario: Retrouver mon choix sur un autre matchup
      Étant donné que j'ai choisi "<choix>" sur le matchup "Ahri vs Zed"
      Quand j'ouvre le matchup "Ahri vs Garen" en "Mid"
      Alors les objets affichés sont ceux de "<choix>"

      Exemples:
        | choix        |
        | Spécialistes |

      @US-5.4
      Exemples: Avec le troisième choix
        | choix    |
        | Master + |

    @US-5.2
    Scénario: Changer de choix pendant la partie
      Étant donné que l'écran "Partie en cours" affiche le matchup "Ahri vs Zed" en "Mid"
      Quand je choisis "Spécialistes"
      Alors les objets affichés sont ceux de "Spécialistes" contre "Zed"

  Règle: Les parties sont cherchées quand je demande le matchup, et les objets se mettent à jour en direct

    @US-5.2 @smoke
    Scénario: Voir les objets se remplir pendant la recherche
      Étant donné que les spécialistes de "Ahri" l'ont jouée 12 fois contre "Zed" en "Mid"
      Et que les objets des meilleurs joueurs sont affichés sur "Ahri vs Zed" en "Mid"
      Quand 5 de ces parties ont été trouvées
      Alors les objets sont calculés sur 5 parties
      Et le compteur "5 parties trouvées, recherche en cours" est affiché

    @US-5.2
    Scénario: Savoir que la recherche est terminée
      Étant donné que les spécialistes de "Ahri" l'ont jouée 12 fois contre "Zed" en "Mid"
      Et que les objets des meilleurs joueurs sont affichés sur "Ahri vs Zed" en "Mid"
      Quand toutes les parties des spécialistes ont été lues
      Alors les objets sont calculés sur 12 parties
      Et le compteur "12 parties trouvées" est affiché

    @US-5.3
    Scénario: Lire toutes les parties, sans limite
      Étant donné que les spécialistes de "Ahri" l'ont jouée 130 fois contre "Zed" en "Mid"
      Et que les objets des meilleurs joueurs sont affichés sur "Ahri vs Zed" en "Mid"
      Quand la recherche va au bout
      Alors les objets sont calculés sur 130 parties
      Et le compteur "130 parties trouvées" est affiché

    @US-5.2
    Scénario: Reprendre une recherche interrompue
      Étant donné que 5 parties des meilleurs joueurs ont été trouvées sur "Ahri vs Zed" en "Mid"
      Et que j'ai quitté le matchup avant la fin de la recherche
      Quand je rouvre les objets des meilleurs joueurs sur "Ahri vs Zed" en "Mid"
      Alors les objets sont aussitôt calculés sur 5 parties
      Et la recherche continue

    @US-5.2
    Scénario: Garder les parties trouvées quand Riot ne répond plus
      Étant donné que 5 parties des meilleurs joueurs ont été trouvées sur "Ahri vs Zed" en "Mid"
      Quand le service Riot devient indisponible
      Alors les objets restent calculés sur 5 parties
      Et le message "Recherche en pause, le service Riot ne répond pas" est affiché

  Règle: La recherche continue jour et nuit, même quand plus personne ne regarde

    @US-5.3 @smoke
    Scénario: Continuer après un redémarrage, sans rouvrir le matchup
      Étant donné que 5 parties des meilleurs joueurs ont été trouvées sur "Ahri vs Zed" en "Mid"
      Et que j'ai quitté le matchup avant la fin de la recherche
      Quand 3 jours passent
      Et que la recherche va au bout sans moi
      Alors les 12 parties sont déjà là quand je rouvre "Ahri vs Zed" en "Mid"

    @US-5.3
    Scénario: Oublier un matchup que personne n'ouvre plus
      Étant donné que 5 parties des meilleurs joueurs ont été trouvées sur "Ahri vs Zed" en "Mid"
      Et que j'ai quitté le matchup avant la fin de la recherche
      Quand 31 jours passent
      Alors la recherche de ce matchup est arrêtée

  Règle: Seuls les spécialistes du champion classés Diamant I ou plus comptent

    @US-5.2
    Plan du scénario: Retenir un spécialiste selon son rang
      Étant donné qu'un joueur "<rang>" du serveur "<serveur>" a "Ahri" parmi ses 3 champions les plus joués
      Quand il joue une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Alors cette partie <résultat> dans les objets des meilleurs joueurs

      Exemples:
        | rang        | serveur | résultat      |
        | Challenger  | EUW     | compte        |
        | Grandmaster | KR      | compte        |
        | Master      | EUW     | compte        |

      @US-5.3
      Exemples: Juste sous le Master
        | rang       | serveur | résultat      |
        | Diamant I  | EUW     | compte        |
        | Diamant I  | KR      | compte        |
        | Diamant II | EUW     | ne compte pas |

    @US-5.2
    Scénario: Ignorer un très bon joueur qui joue rarement le champion
      Étant donné qu'un joueur "Challenger" du serveur "KR" n'a pas "Ahri" parmi ses 3 champions les plus joués
      Quand il joue une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Alors cette partie ne compte pas dans les objets des meilleurs joueurs

  Règle: Seules comptent les parties Solo/Duo du matchup exact, sur les 3 derniers patchs

    @US-5.2
    Plan du scénario: Ignorer une partie qui n'est pas celle du matchup demandé
      Étant donné qu'un spécialiste de "Ahri" a joué "Ahri" contre "<adversaire>" en "<rôle>" en file "<file>"
      Quand j'ouvre les objets des meilleurs joueurs sur "Ahri vs Zed" en "Mid"
      Alors le texte "Aucune partie des meilleurs joueurs sur ce matchup" est affiché

      Exemples:
        | adversaire | rôle | file     |
        | Garen      | Mid  | Solo/Duo |
        | Zed        | Top  | Solo/Duo |
        | Zed        | Mid  | Flex     |

    @US-5.2
    Plan du scénario: Ne garder que les 3 derniers patchs
      Étant donné qu'un spécialiste de "Ahri" a joué "Ahri" contre "Zed" en "Mid" sur le patch "<patch>"
      Quand j'ouvre les objets des meilleurs joueurs sur "Ahri vs Zed" en "Mid"
      Alors cette partie <résultat> dans les objets des meilleurs joueurs

      Exemples:
        | patch | résultat      |
        | 16.24 | compte        |
        | 16.22 | compte        |
        | 16.21 | ne compte pas |

  Règle: Avec « Master + », toutes les parties des joueurs Master et plus comptent, spécialistes ou non

    @US-5.4 @smoke
    Plan du scénario: Compter un joueur Master et plus même s'il joue rarement le champion
      Étant donné qu'un joueur "<rang>" du serveur "<serveur>" n'a pas "Ahri" parmi ses 3 champions les plus joués
      Quand il joue une partie "Solo/Duo" avec "Ahri" contre "Zed" en "Mid"
      Alors cette partie <master> dans les objets "Master +"
      Et elle ne compte pas dans les objets "Spécialistes"

      Exemples:
        | rang        | serveur | master        |
        | Challenger  | KR      | compte        |
        | Grandmaster | EUW     | compte        |
        | Master      | EUW     | compte        |
        | Diamant I   | KR      | ne compte pas |

    @US-5.4
    Scénario: Compter aussi le joueur d'en face quand il est Master et plus
      Étant donné qu'un joueur "Master" joue "Ahri" contre un joueur "Challenger" qui joue "Zed", en "Mid"
      Quand la lecture des parties Master + va au bout
      Alors "Ahri vs Zed" en "Mid" compte 1 partie dans les objets "Master +"
      Et "Zed vs Ahri" en "Mid" compte 1 partie dans les objets "Master +"

    @US-5.4
    Scénario: Ignorer le joueur d'en face quand il est sous le Master
      Étant donné qu'un joueur "Master" joue "Ahri" contre un joueur "Diamant I" qui joue "Zed", en "Mid"
      Quand la lecture des parties Master + va au bout
      Alors "Ahri vs Zed" en "Mid" compte 1 partie dans les objets "Master +"
      Et "Zed vs Ahri" en "Mid" compte 0 partie dans les objets "Master +"

    @US-5.4
    Plan du scénario: Ne garder que le Solo/Duo des 3 derniers patchs
      Étant donné qu'un joueur "Master" a joué "Ahri" contre "Zed" en "Mid" en file "<file>" sur le patch "<patch>"
      Quand la lecture des parties Master + va au bout
      Alors "Ahri vs Zed" en "Mid" compte <parties> dans les objets "Master +"

      Exemples:
        | file     | patch | parties  |
        | Solo/Duo | 16.22 | 1 partie |
        | Solo/Duo | 16.21 | 0 partie |
        | Flex     | 16.24 | 0 partie |

  Règle: Je vois où en est la lecture des parties Master +

    @US-5.4
    Scénario: Suivre la première lecture
      Étant donné que 4 joueurs "Master" ont joué "Ahri" contre "Zed" en "Mid"
      Et que les objets "Master +" sont affichés sur "Ahri vs Zed" en "Mid"
      Quand les parties d'un de ces joueurs ont été lues
      Alors l'avancement "Lecture des parties Master + : 25 %" est affiché
      Et les objets sont calculés sur 1 partie

    @US-5.4
    Scénario: Ne plus voir l'avancement une fois tout lu
      Étant donné que 4 joueurs "Master" ont joué "Ahri" contre "Zed" en "Mid"
      Et que les objets "Master +" sont affichés sur "Ahri vs Zed" en "Mid"
      Quand la lecture des parties Master + va au bout
      Alors aucun avancement n'est affiché
      Et les objets sont calculés sur 4 parties
