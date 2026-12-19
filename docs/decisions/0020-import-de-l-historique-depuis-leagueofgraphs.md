# 0020. Import de l'historique de rang depuis LeagueOfGraphs

- **Date** : 19/12/2026
- **Statut** : Acceptée, complète l'[ADR 0007](0007-historique-du-rang-releve-par-l-application.md)

## Contexte

L'historique de l'application commence au premier relevé ([ADR 0007](0007-historique-du-rang-releve-par-l-application.md)), car Riot ne garde pas les LP. LeagueOfGraphs affiche, sur la page d'un profil, un historique plus ancien. L'ADR 0007 avait écarté les sites tiers comme source.

## Décision

Le joueur peut **demander** l'import de son historique depuis les paramètres de l'application PC (US-1.11) :

- Electron ouvre la page du profil dans une **fenêtre visible**, comme un navigateur. L'application ne contourne aucune protection : si le site demande une vérification, c'est le joueur qui la passe. Elle ne se fait pas passer pour un autre navigateur.
- Les données sont lues dans la page chargée, puis envoyées à l'API.
- Seuls les relevés **antérieurs** au premier relevé de l'application sont ajoutés : un relevé exact n'est jamais remplacé, et un second import n'ajoute rien.

Aucun import automatique ni en tâche de fond. L'API et le serveur n'interrogent jamais LeagueOfGraphs : le relevé automatique reste celui de Riot.

## Conséquences

- La page n'est pas une API : un changement du site peut casser l'import sans prévenir.
- **Les conditions d'utilisation de LeagueOfGraphs n'ont pas été vérifiées.** À faire avant de publier une version qui contient l'import.
- Les trous entre deux relevés de l'application ne sont pas comblés.
- Les relevés importés ne disent ni la partie jouée ni le champion.
