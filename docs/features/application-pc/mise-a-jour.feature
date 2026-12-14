# language: fr
Fonctionnalité: Mise à jour de l'application PC
  Pour avoir toujours la dernière version sans rien télécharger,
  l'application cherche, télécharge et installe seule ses mises à jour,
  sans jamais déranger une partie.

  Contexte:
    Étant donné que la version "0.1.1" de l'application est installée

  Règle: Une nouvelle version est trouvée et téléchargée sans rien demander

    @US-4.4 @smoke
    Scénario: Trouver une nouvelle version à l'ouverture
      Étant donné que la version "0.1.2" est publiée
      Quand j'ouvre l'application
      Alors la mise à jour vers la version "0.1.2" est proposée

    @US-4.4
    Scénario: Trouver une version publiée pendant que l'application est ouverte
      Étant donné que l'application est ouverte
      Quand la version "0.1.2" est publiée
      Et qu'une heure passe
      Alors la mise à jour vers la version "0.1.2" est proposée

    @US-4.4
    Scénario: Ne rien proposer quand l'application est à jour
      Quand j'ouvre l'application
      Alors aucune mise à jour n'est proposée

  Règle: Je peux chercher une mise à jour quand je veux

    @US-4.5
    Scénario: Vérifier que l'application est à jour
      Étant donné que l'application est ouverte
      Quand je cherche une mise à jour
      Alors la recherche indique que l'application est à jour en version "0.1.1"

    @US-4.5
    Scénario: Trouver une mise à jour sans attendre la prochaine recherche
      Étant donné que l'application est ouverte
      Et que la version "0.1.2" est publiée
      Quand je cherche une mise à jour
      Alors la recherche indique que la version "0.1.2" se télécharge
      Et la mise à jour vers la version "0.1.2" est proposée une fois téléchargée

    @US-4.5
    Scénario: Chercher une mise à jour déjà téléchargée
      Étant donné qu'une mise à jour vers la version "0.1.2" est prête
      Quand je cherche une mise à jour
      Alors la recherche indique que la version "0.1.2" est prête

    @US-4.5
    Scénario: Chercher une mise à jour sans Internet
      Étant donné que l'application est ouverte
      Et qu'Internet est coupé
      Quand je cherche une mise à jour
      Alors la recherche indique qu'elle a échoué

    @US-4.5
    Scénario: Perdre Internet pendant le téléchargement
      Étant donné que l'application est ouverte
      Et que la version "0.1.2" est publiée
      Quand je cherche une mise à jour
      Et qu'Internet se coupe pendant le téléchargement
      Alors la recherche indique qu'elle a échoué
      Et aucune mise à jour n'est proposée

    @US-4.5
    Scénario: Chercher une mise à jour pendant une partie
      Étant donné que l'application est ouverte
      Et que je suis en partie
      Et que la version "0.1.2" est publiée
      Quand je cherche une mise à jour
      Et que le téléchargement se termine
      Alors la recherche indique que la version "0.1.2" est prête
      Mais aucune mise à jour n'est proposée

  Règle: La mise à jour s'installe quand je le veux, ou à la fermeture

    @US-4.4
    Scénario: Redémarrer pour mettre à jour
      Étant donné qu'une mise à jour vers la version "0.1.2" est prête
      Quand j'appuie sur "Redémarrer"
      Alors l'application redémarre en version "0.1.2"

    @US-4.4
    Scénario: Installer la mise à jour en fermant l'application
      Étant donné qu'une mise à jour vers la version "0.1.2" est prête
      Quand je ferme l'application
      Alors la version "0.1.2" est installée

  Règle: Une mise à jour ne dérange jamais une partie

    @US-4.4
    Scénario: Attendre la fin de la partie pour proposer la mise à jour
      Étant donné que je suis en partie
      Et que la version "0.1.2" est publiée
      Quand j'ouvre l'application
      Alors aucune mise à jour n'est proposée

    @US-4.4
    Scénario: Proposer la mise à jour une fois la partie terminée
      Étant donné qu'une mise à jour vers la version "0.1.2" attend la fin de ma partie
      Quand ma partie se termine
      Alors la mise à jour vers la version "0.1.2" est proposée

  Règle: Une recherche qui échoue ne dérange pas et sera refaite

    @US-4.4
    Scénario: Réessayer après une coupure d'Internet
      Étant donné que la version "0.1.2" est publiée
      Et qu'Internet est coupé
      Et que l'application est ouverte
      Quand Internet revient
      Et qu'une heure passe
      Alors la mise à jour vers la version "0.1.2" est proposée
