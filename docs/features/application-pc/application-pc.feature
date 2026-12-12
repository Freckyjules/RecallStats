# language: fr
Fonctionnalité: Application PC
  Pour garder la détection automatique même quand le serveur de RecallStats est hébergé ailleurs,
  ma partie est reconnue par l'application ouverte sur le PC où je joue, jamais par le serveur.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Ma partie est reconnue par l'application ouverte sur le PC où je joue

    @US-4.1 @smoke
    Scénario: Reconnaître ma partie depuis l'application PC
      Étant donné que l'application PC est ouverte
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri"
      Alors l'écran "Partie en cours" est affiché
      Et le champion affiché est "Ahri"

    @US-4.1
    Scénario: Ne pas reconnaître ma partie depuis un simple navigateur
      Étant donné que RecallStats est ouvert dans un navigateur, sans l'application PC
      Quand "Zephyr#EUW" lance une partie "Solo/Duo" avec "Ahri"
      Alors l'écran "Partie en cours" n'est pas affiché

  Règle: Une partie reconnue par l'application PC est visible aussi dans un navigateur

    @US-4.1
    Scénario: Suivre ma partie sur un autre écran
      Étant donné que l'application PC a reconnu la partie "Solo/Duo" de "Zephyr#EUW" avec "Ahri"
      Quand j'ouvre RecallStats dans un navigateur
      Alors l'écran "Partie en cours" est affiché
      Et le champion affiché est "Ahri"

  Règle: Fermer l'application PC pendant une partie ne fait pas perdre le matchup

    @US-4.1
    Scénario: Retrouver mon adversaire après avoir rouvert l'application PC
      Étant donné que le matchup affiché est "Ahri vs Zed"
      Quand je choisis "Garen" comme adversaire
      Et que je ferme l'application PC pendant 3 minutes puis la rouvre
      Alors le matchup affiché est "Ahri vs Garen"
