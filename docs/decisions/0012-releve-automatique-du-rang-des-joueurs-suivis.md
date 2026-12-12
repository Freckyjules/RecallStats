# 0012. Relevé automatique du rang des joueurs suivis

- **Date** : 12/12/2026
- **Statut** : Acceptée

## Contexte

L'[ADR 0007](0007-historique-du-rang-releve-par-l-application.md) relève le rang à chaque mise à jour des statistiques, donc seulement quand RecallStats est ouvert. Riot ne donne que les LP du moment : plusieurs parties jouées application fermée ne laissent qu'un seul point, et les autres sont perdus pour de bon.

L'API sera hébergée et disponible en permanence ([ADR 0011](0011-hebergement-de-l-api-sur-le-raspberry-pi.md)) : elle peut relever le rang toute seule.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| S'abonner à un joueur chez Riot | immédiat, aucun appel inutile | n'existe pas : l'API de Riot répond, elle ne prévient jamais (sauf pour les parties créées avec un code de tournoi) |
| Être prévenu par l'application PC en fin de partie | immédiat | rien si l'application est fermée ; existe déjà, en complément |
| **Vérifier régulièrement depuis l'API** | marche tout éteint chez le joueur | un appel par joueur et par vérification |

## Décision

- Une tâche de fond de l'API vérifie le rang de **tous les joueurs suivis**, l'un après l'autre, toutes les **5 minutes** (`RankSurvey:IntervalMinutes`). C'est plus court qu'une partie : chacune a son point.
- **Tout compte déclaré reste un joueur suivi.** Un seul est affiché à la fois, marqué dans la même table ; déclarer un compte ne supprime plus le précédent.
- La vérification réutilise la mise à jour existante, avec le même verrou et les mêmes règles de relevé que l'ADR 0007.
- Riot chiffre les identifiants de joueurs (PUUID) selon la clé : avec la clé d'une autre application Riot, il refuse ceux déjà connus. Le joueur est alors **retrouvé par son Riot ID**, et son historique (parties, relevés, notes) passe sous le nouvel identifiant.
- Une panne de Riot, ou un joueur en erreur, est journalisée et n'arrête ni les autres joueurs ni les vérifications suivantes.

## Conséquences

- Riot n'a pas d'appel groupé : il faut **un appel par joueur**, plus deux par file quand une partie vient d'être jouée. La clé autorise 100 appels toutes les 2 minutes, soit 250 en 5 minutes : 10 joueurs en utilisent 4 %, 100 joueurs 40 %. Au-delà, il faudra vérifier moins souvent les joueurs inactifs.
- L'API étant en accès libre, chacun peut ajouter des joueurs à la liste, et rien ne permet encore d'en retirer.
- Le compte affiché reste commun à tous les appareils. Le rendre propre à chacun fera l'objet d'une autre US.
