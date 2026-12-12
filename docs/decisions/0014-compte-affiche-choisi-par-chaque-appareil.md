# 0014. Compte affiché choisi par chaque appareil

- **Date** : 12/12/2026
- **Statut** : Acceptée

## Contexte

RecallStats a d'abord tourné sur un seul PC, pour un seul joueur : l'API gardait dans sa base le compte affiché, et répondait toujours pour lui. Depuis qu'elle est hébergée ([ADR 0011](0011-hebergement-de-l-api-sur-le-raspberry-pi.md)), plusieurs joueurs l'utilisent : quand l'un change de compte, il le change pour tous les autres. La partie en cours a le même défaut, car l'API n'en retient qu'une seule.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Garder un compte affiché par appareil dans la base de l'API | le front ne change presque pas | il faut identifier et nettoyer les appareils, pour une simple préférence d'affichage |
| Mettre le joueur dans chaque adresse (`/api/players/…`) | lisible, habituel pour une API | toutes les adresses changent ; le Riot ID se retrouve dans les journaux des serveurs traversés |
| **Annoncer le joueur dans un en-tête de chaque demande** | un seul endroit à écrire de chaque côté ; les adresses ne changent pas | moins visible quand on appelle l'API à la main |
| Ajouter une connexion avec mot de passe | protège aussi les notes | bien plus gros, et pas nécessaire pour afficher le bon compte |

## Décision

- **L'appareil retient le compte affiché**, dans le stockage local du front. L'API n'a plus de compte affiché : elle sert le joueur demandé, s'il fait partie des joueurs suivis.
- Le front l'annonce à chaque demande avec deux en-têtes : `X-Player-Riot-Id`, encodé comme dans une adresse pour accepter les accents, et `X-Player-Region`. L'application PC les transmet.
- Le joueur est désigné par son **Riot ID et son serveur**. Le PUUID change avec la clé Riot ([ADR 0012](0012-releve-automatique-du-rang-des-joueurs-suivis.md)), et le numéro en base pourrait désigner quelqu'un d'autre après une remise à zéro.
- La liste des joueurs suivis reste commune : c'est elle que lit le relevé automatique.
- L'API retient **une partie en cours par joueur**.

## Conséquences

- Chacun voit son compte et sa partie, même en jouant en même temps.
- Un appareil sans compte demande « Quel est ton compte ? » et propose les joueurs suivis. C'est aussi ce qui arrive une fois sur chaque appareil déjà utilisé, à l'arrivée de cette version.
- Après un changement de Riot ID, il faut déclarer le nouveau sur chaque appareil.
- Une application PC d'avant cette version n'annonce aucun joueur : elle redemande le compte tant qu'elle n'est pas mise à jour.
- Ce n'est **pas une protection** : sans connexion, n'importe qui peut encore afficher un joueur suivi, et lire ou modifier ses notes.
