# language: fr
Fonctionnalité: Compte suivi
  Pour que l'application sache quel joueur je suis,
  je déclare mon compte avec mon Riot ID et mon serveur,
  et l'application le retient.

  Règle: Le joueur déclare son compte avec son Riot ID et son serveur

    @US-1.1 @smoke
    Scénario: Déclarer son compte avec un Riot ID existant
      Étant donné que le joueur "Zephyr#EUW" existe sur le serveur "EUW"
      Quand je déclare le Riot ID "Zephyr#EUW" sur le serveur "EUW"
      Alors le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Le serveur proposé par défaut est EUW

    @US-1.1
    Scénario: Serveur présélectionné quand aucun compte n'est suivi
      Étant donné qu'aucun compte n'est suivi
      Quand j'ouvre l'application
      Alors le serveur "EUW" est présélectionné

  Règle: Le Riot ID ne tient pas compte des majuscules, comme dans le jeu

    @US-1.1
    Scénario: Déclarer son compte en saisissant le Riot ID en minuscules
      Étant donné que le joueur "Zephyr#EUW" existe sur le serveur "EUW"
      Quand je déclare le Riot ID "zephyr#euw" sur le serveur "EUW"
      Alors le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: L'application retient le compte suivi d'un lancement à l'autre

    @US-1.1 @smoke
    Scénario: Retrouver son compte au lancement suivant
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Quand je relance l'application
      Alors le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Et aucun Riot ID ne m'est demandé

  Règle: Un Riot ID sans joueur sur le serveur choisi est refusé

    @US-1.1
    Plan du scénario: Refuser un Riot ID qui ne correspond à aucun joueur du serveur
      Étant donné qu'aucun joueur "<riot_id>" n'existe sur le serveur "EUW"
      Quand je déclare le Riot ID "<riot_id>" sur le serveur "EUW"
      Alors le message "Aucun joueur trouvé avec ce Riot ID sur ce serveur" est affiché

      Exemples:
        | riot_id      |
        | Inconnu#0000 |
        | Zephyr       |
        | #EUW         |
        | Zephyr#      |

    @US-1.1
    Scénario: Refuser un compte qui n'a jamais joué sur le serveur choisi
      Étant donné que le joueur "Nova#NA1" existe sur le serveur "NA"
      Et que "Nova#NA1" n'a jamais joué sur le serveur "EUW"
      Quand je déclare le Riot ID "Nova#NA1" sur le serveur "EUW"
      Alors le message "Aucun joueur trouvé avec ce Riot ID sur ce serveur" est affiché

  Règle: Le joueur peut changer de compte suivi, un seul compte est affiché à la fois

    @US-1.1
    Scénario: Remplacer le compte suivi par un autre
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Et que le joueur "Nova#NA1" existe sur le serveur "NA"
      Quand je déclare le Riot ID "Nova#NA1" sur le serveur "NA"
      Alors le compte suivi est "Nova#NA1" sur le serveur "NA"

    @US-1.1
    Scénario: Garder le compte suivi quand le nouveau Riot ID est refusé
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Et qu'aucun joueur "Inconnu#0000" n'existe sur le serveur "EUW"
      Quand je déclare le Riot ID "Inconnu#0000" sur le serveur "EUW"
      Alors le message "Aucun joueur trouvé avec ce Riot ID sur ce serveur" est affiché
      Et le compte suivi est toujours "Zephyr#EUW" sur le serveur "EUW"

  Règle: Chaque appareil garde son propre compte affiché

    @US-1.6 @smoke
    Scénario: Garder mon compte quand un ami affiche le sien
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Et que le joueur "Nova#NA1" existe sur le serveur "NA"
      Quand mon ami déclare le Riot ID "Nova#NA1" sur le serveur "NA" depuis son appareil
      Alors le compte suivi est toujours "Zephyr#EUW" sur le serveur "EUW"
      Et le compte suivi sur l'appareil de mon ami est "Nova#NA1"

    @US-1.6
    Scénario: Proposer les joueurs déjà suivis sur un nouvel appareil
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Quand j'ouvre RecallStats sur un nouvel appareil
      Alors mon Riot ID m'est demandé
      Et le seul joueur suivi est "Zephyr#EUW"

  Règle: Tout compte déjà déclaré reste dans la liste des joueurs suivis

    @US-1.5 @smoke
    Scénario: Garder l'ancien compte parmi les joueurs suivis
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Et que le joueur "Nova#NA1" existe sur le serveur "NA"
      Quand je déclare le Riot ID "Nova#NA1" sur le serveur "NA"
      Alors les joueurs suivis sont "Nova#NA1" et "Zephyr#EUW"
      Et le compte suivi est "Nova#NA1" sur le serveur "NA"

    @US-1.5
    Scénario: Ne pas ajouter deux fois le même joueur
      Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"
      Quand je déclare le Riot ID "zephyr#euw" sur le serveur "EUW"
      Alors le seul joueur suivi est "Zephyr#EUW"

  Règle: Le joueur est prévenu quand le service Riot ne répond pas

    @US-1.1
    Scénario: Prévenir que le service Riot est indisponible
      Étant donné que le service Riot est indisponible
      Quand je déclare le Riot ID "Zephyr#EUW" sur le serveur "EUW"
      Alors le message "Service Riot indisponible, réessayez dans quelques instants" est affiché
