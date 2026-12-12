# language: fr
Fonctionnalité: Partie en cours
  Pour ne rien avoir à saisir,
  l'application détecte seule que je suis en partie, quel champion je joue
  et contre quel adversaire de lane.
  La détection se fait au lancement de la partie, pas pendant la sélection des champions.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Une partie est détectée à son lancement, avec le champion joué

    @US-2.1 @smoke
    Scénario: Détecter une partie classée au lancement
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri"
      Alors l'écran "Partie en cours" est affiché
      Et le champion affiché est "Ahri"

    @US-2.1
    Scénario: Ne pas détecter de partie pendant la sélection des champions
      Quand "Zephyr#EUW" est en sélection des champions avec "Ahri"
      Alors l'écran "Partie en cours" n'est pas affiché

  Règle: Les parties Solo/Duo, Flex et Normale sont prises en charge, les autres modes sont signalés

    @US-2.1
    Plan du scénario: Détecter une partie d'un mode pris en charge
      Quand "Zephyr#EUW" lance une partie "<mode>" avec "Ahri"
      Alors l'écran "Partie en cours" est affiché
      Et le champion affiché est "Ahri"

      Exemples:
        | mode     |
        | Solo/Duo |
        | Flex     |
        | Normale  |

    @US-2.1
    Plan du scénario: Signaler une partie d'un mode non pris en charge
      Quand "Zephyr#EUW" lance une partie "<mode>" avec "Ahri"
      Alors le message "Mode non pris en charge" est affiché

      Exemples:
        | mode  |
        | ARAM  |
        | Arena |

  Règle: Une partie déjà commencée est détectée à l'ouverture de l'application

    @US-2.1
    Scénario: Détecter une partie en cours en ouvrant l'application
      Étant donné que "Zephyr#EUW" est en partie "Solo/Duo" avec "Ahri" depuis 10 minutes
      Quand j'ouvre l'application
      Alors l'écran "Partie en cours" est affiché
      Et le champion affiché est "Ahri"

  Règle: Une partie jouée avec un autre compte que le compte suivi est signalée

    @US-2.1
    Scénario: Proposer de suivre le compte qui joue la partie
      Quand "Nova#EUW" lance une partie "Solo/Duo" avec "Ahri"
      Alors le message "Cette partie est jouée avec un autre compte que le compte suivi" est affiché
      Et le bouton "Suivre ce compte" est proposé

    @US-2.1
    Scénario: Suivre le compte qui joue la partie
      Étant donné que "Nova#EUW" joue une partie "Solo/Duo" avec "Ahri"
      Quand j'appuie sur "Suivre ce compte"
      Alors le compte suivi est "Nova#EUW" sur le serveur "EUW"
      Et l'écran "Partie en cours" est affiché

  Règle: Chaque joueur suivi a sa propre partie en cours

    @US-1.6 @smoke
    Scénario: Suivre deux parties en même temps
      Étant donné que "Zephyr#EUW" joue une partie "Solo/Duo" avec "Ahri"
      Et que mon ami affiche le compte "Nova#EUW" sur son appareil
      Quand mon ami joue avec "Nova#EUW" une partie "Solo/Duo" avec "Garen"
      Alors la partie affichée chez mon ami est jouée avec "Garen"
      Et la partie affichée chez moi est toujours jouée avec "Ahri"

    @US-1.6
    Scénario: Garder ma partie quand un ami regarde mon compte en jouant avec le sien
      Étant donné que "Zephyr#EUW" joue une partie "Solo/Duo" avec "Ahri"
      Et que mon ami affiche le compte "Zephyr#EUW" sur son appareil
      Quand mon ami joue avec "Nova#EUW" une partie "Solo/Duo" avec "Garen"
      Alors la partie affichée chez moi est toujours jouée avec "Ahri"

  Règle: À la fin de la partie, l'application revient aux statistiques et propose d'écrire une note

    @US-2.1
    Scénario: Revenir aux statistiques à la fin de la partie
      Étant donné que "Zephyr#EUW" joue une partie "Solo/Duo" avec "Ahri"
      Quand la partie se termine
      Alors l'écran des statistiques est affiché
      Et les statistiques de "Zephyr#EUW" sont mises à jour
      Et l'application propose d'écrire une note sur le matchup

  Règle: Sans partie en cours, l'application attend

    @US-2.1
    Scénario: Attendre une partie quand aucune n'est en cours
      Étant donné que "Zephyr#EUW" n'est pas en partie
      Quand j'ouvre l'écran "Partie en cours"
      Alors le message "En attente d'une partie" est affiché

    @US-2.1
    Scénario: Attendre une partie quand League of Legends est fermé
      Étant donné que League of Legends n'est pas lancé
      Quand j'ouvre l'écran "Partie en cours"
      Alors le message "En attente d'une partie" est affiché

  Règle: Les parties regardées en spectateur, les replays et l'outil d'entraînement ne sont pas détectés

    @US-2.1
    Plan du scénario: Ignorer ce qui n'est pas une vraie partie
      Quand "Zephyr#EUW" lance <activite>
      Alors l'écran "Partie en cours" n'est pas affiché

      Exemples:
        | activite                       |
        | une partie en spectateur       |
        | un replay                      |
        | l'outil d'entraînement         |

  Règle: Mon adversaire est le champion ennemi qui joue le même rôle que moi

    @US-2.2 @smoke
    Scénario: Afficher le matchup contre l'adversaire du même rôle
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors le matchup affiché est "Ahri vs Zed"

    @US-2.2
    Scénario: Afficher seulement l'adversaire direct en botlane
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Jinx" en "ADC"
      Et que l'équipe ennemie joue "Caitlyn" en "ADC" et "Lux" en "Support"
      Alors le matchup affiché est "Jinx vs Caitlyn"
      Et "Lux" n'est pas affiché dans le matchup

  Règle: Si le rôle ennemi est inconnu, je choisis mon adversaire parmi les cinq champions ennemis

    @US-2.2
    Scénario: Proposer les cinq champions ennemis quand les rôles ennemis sont inconnus
      Étant donné que "Zephyr#EUW" joue une partie "Normale" avec "Ahri" en "Mid"
      Et que les rôles de l'équipe ennemie sont inconnus
      Quand j'ouvre l'écran "Partie en cours"
      Alors les 5 champions ennemis sont proposés comme adversaire

    @US-2.2
    Scénario: Choisir son adversaire parmi les champions ennemis proposés
      Étant donné que "Zephyr#EUW" joue une partie "Normale" avec "Ahri" en "Mid"
      Et que les 5 champions ennemis sont proposés comme adversaire
      Quand je choisis "Zed" comme adversaire
      Alors le matchup affiché est "Ahri vs Zed"

  Règle: Je peux corriger mon adversaire à la main

    @US-2.2
    Scénario: Changer d'adversaire après un échange de lane
      Étant donné que le matchup affiché est "Ahri vs Zed"
      Quand je choisis "Garen" comme adversaire
      Alors le matchup affiché est "Ahri vs Garen"

  Règle: Le matchup affiche mon historique sur ce même matchup, dans le même rôle, toutes files confondues

    @US-2.2
    Scénario: Afficher mon historique sur le matchup
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors le texte "Mon historique : 5 parties, 60,0 %" est affiché

    @US-2.2
    Scénario: Ne pas compter le même matchup joué dans un autre rôle
      Étant donné que "Zephyr#EUW" a joué 5 parties avec "Ahri" contre "Zed" en "Mid", dont 3 victoires, toutes files confondues
      Et que "Zephyr#EUW" a joué 2 parties avec "Ahri" contre "Zed" en "Top", dont 2 victoires, toutes files confondues
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors le texte "Mon historique : 5 parties, 60,0 %" est affiché

    @US-2.2
    Scénario: Signaler un premier matchup
      Étant donné que "Zephyr#EUW" n'a jamais joué "Ahri" contre "Zed" en "Mid"
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid"
      Alors le texte "Premier matchup contre Zed" est affiché

  Règle: Seuls les champions ennemis sont affichés, jamais les Riot ID des adversaires

    @US-2.2
    Scénario: Ne pas afficher le Riot ID de l'adversaire
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri" en "Mid"
      Et que l'équipe ennemie joue "Zed" en "Mid" avec le compte "Rival#EUW"
      Alors le matchup affiché est "Ahri vs Zed"
      Et "Rival#EUW" n'est affiché nulle part
