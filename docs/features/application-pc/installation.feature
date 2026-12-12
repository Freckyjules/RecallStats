# language: fr
Fonctionnalité: Installation de l'application PC
  Pour ne plus rien démarrer à la main,
  j'installe RecallStats une fois et je l'ouvre d'un double-clic.
  L'application contient ses écrans et prend ses données sur le serveur de RecallStats.

  Règle: L'application installée s'ouvre sans rien démarrer d'autre

    @US-4.2 @smoke
    Scénario: Ouvrir l'application installée
      Étant donné que l'application est installée
      Quand j'ouvre l'application
      Alors l'écran d'accueil s'affiche
      Et mes données viennent du serveur de RecallStats

    @US-4.2
    Scénario: Enregistrer une note depuis l'application installée
      Étant donné que l'application est installée
      Quand j'enregistre la note "Attendre son E" depuis l'application
      Alors le serveur de RecallStats reçoit la note "Attendre son E"

  Règle: Un serveur injoignable n'empêche pas l'application de s'ouvrir

    @US-4.2
    Scénario: Ouvrir l'application quand le serveur ne répond pas
      Étant donné que l'application est installée
      Et que le serveur de RecallStats ne répond pas
      Quand j'ouvre l'application
      Alors l'écran d'accueil s'affiche
      Et l'application signale que le serveur est injoignable
