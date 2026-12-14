# language: fr
Fonctionnalité: Paramètres de l'application PC
  Pour que RecallStats ne s'ouvre pas par-dessus ce que je fais,
  je choisis l'écran et l'affichage de sa fenêtre.

  Contexte:
    Étant donné que le PC a un écran principal et un second écran

  Règle: L'application s'ouvre sur l'écran choisi, l'écran principal par défaut

    @US-4.6
    Scénario: Ouvrir sur l'écran principal sans rien avoir choisi
      Quand j'ouvre l'application
      Alors la fenêtre est sur l'écran "principal"
      Et la fenêtre est en affichage "Fenêtré"

    @US-4.6 @smoke
    Scénario: Ouvrir sur l'écran choisi
      Étant donné que j'ai choisi l'écran "second"
      Quand j'ouvre l'application
      Alors la fenêtre est sur l'écran "second"

    @US-4.6
    Scénario: Ouvrir sur l'écran principal quand l'écran choisi est débranché
      Étant donné que j'ai choisi l'écran "second"
      Et que l'écran "second" est débranché
      Quand j'ouvre l'application
      Alors la fenêtre est sur l'écran "principal"

    @US-4.6
    Scénario: Retrouver l'écran choisi quand il est rebranché
      Étant donné que j'ai choisi l'écran "second"
      Et que l'écran "second" a été débranché, puis rebranché
      Quand j'ouvre l'application
      Alors la fenêtre est sur l'écran "second"

  Règle: L'application s'ouvre dans l'affichage choisi

    @US-4.6
    Plan du scénario: Ouvrir dans l'affichage choisi
      Étant donné que j'ai choisi l'affichage "<affichage>"
      Quand j'ouvre l'application
      Alors la fenêtre est en affichage "<affichage>"

      Exemples:
        | affichage   |
        | Fenêtré     |
        | Agrandi     |
        | Plein écran |

  Règle: Un choix s'applique tout de suite

    @US-4.6
    Scénario: Déplacer la fenêtre en choisissant un autre écran
      Étant donné que j'ai choisi l'affichage "Plein écran"
      Et que l'application est déjà ouverte
      Quand je choisis l'écran "second"
      Alors la fenêtre est sur l'écran "second"
      Et la fenêtre est en affichage "Plein écran"
