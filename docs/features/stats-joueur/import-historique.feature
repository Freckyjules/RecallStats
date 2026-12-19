# language: fr
Fonctionnalité: Import de l'historique de rang
  Pour voir ma progression d'avant RecallStats,
  j'importe depuis les paramètres l'historique que LeagueOfGraphs affiche sur mon profil.
  L'application PC lit la page, puis les relevés rejoignent ma courbe d'évolution.

  Contexte:
    Étant donné que le compte suivi est "Zephyr#EUW" sur le serveur "EUW"

  Règle: Les relevés importés tracent le début de la courbe

    @US-1.11 @smoke
    Scénario: Importer un historique
      Quand j'importe l'historique suivant :
        | file     | date       | rang      | lp |
        | Solo/Duo | 01/11/2026 | Argent I  | 80 |
        | Solo/Duo | 05/11/2026 | Or IV     | 12 |
        | Solo/Duo | 10/11/2026 | Or II     | 45 |
      Alors l'import annonce 3 relevés ajoutés et 0 ignoré
      Et la courbe affiche 3 points
      Et le dernier point correspond à "Or II 45 LP"

  Règle: Les relevés pris par l'application ne sont jamais remplacés

    @US-1.11
    Scénario: N'ajouter que les relevés antérieurs au premier relevé de l'application
      Étant donné que l'application enregistre le rang de "Zephyr#EUW" depuis le 01/12/2026
      Quand j'importe l'historique suivant :
        | file     | date       | rang     | lp |
        | Solo/Duo | 01/11/2026 | Argent I | 80 |
        | Solo/Duo | 05/12/2026 | Or III   | 10 |
      Alors l'import annonce 1 relevé ajouté et 1 ignoré
      Et la courbe affiche 2 points
      Et le dernier point correspond à "Or II 45 LP"

    @US-1.11
    Scénario: Un nouvel import remplace le précédent
      Étant donné que j'ai importé l'historique suivant :
        | file     | date       | rang     | lp |
        | Solo/Duo | 01/11/2026 | Argent I | 80 |
        | Solo/Duo | 05/11/2026 | Or IV    | 12 |
      Quand j'importe l'historique suivant :
        | file     | date       | rang     | lp |
        | Solo/Duo | 01/11/2026 | Argent I | 80 |
        | Solo/Duo | 05/11/2026 | Or IV    | 12 |
      Alors l'import annonce 2 relevés ajoutés et 0 ignoré
      Et la courbe affiche 2 points

  Règle: Chaque file a son propre historique

    @US-1.11
    Scénario: Importer la Flex à côté de la Solo/Duo
      Quand j'importe l'historique suivant :
        | file     | date       | rang     | lp |
        | Solo/Duo | 01/11/2026 | Or IV    | 12 |
        | Flex     | 02/11/2026 | Fer II   | 96 |
      Et que je choisis la file "Flex" pour l'évolution
      Alors la courbe affiche 1 point
      Et le dernier point correspond à "Fer II 96 LP"

  Règle: Les relevés aberrants du site ne sont pas repris

    @US-1.11
    Scénario: Écarter les allers-retours impossibles
      Quand j'importe l'historique suivant :
        | file     | date       | rang      | lp |
        | Solo/Duo | 01/11/2026 | Bronze I  | 5  |
        | Solo/Duo | 02/11/2026 | Fer I     | 76 |
        | Solo/Duo | 03/11/2026 | Bronze I  | 5  |
        | Solo/Duo | 04/11/2026 | Fer I     | 76 |
        | Solo/Duo | 05/11/2026 | Bronze I  | 5  |
        | Solo/Duo | 06/11/2026 | Argent IV | 10 |
      Alors l'import annonce 2 relevés ajoutés et 4 ignorés
      Et la courbe affiche 2 points
      Et le dernier point correspond à "Argent IV 10 LP"
