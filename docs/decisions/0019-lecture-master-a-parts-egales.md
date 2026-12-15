# 0019. Lecture « Master + » à parts égales avec la recherche des spécialistes

- **Date** : 15/12/2026
- **Statut** : Acceptée, remplace le point « Appels » de l'[ADR 0018](0018-parties-des-joueurs-master-lues-une-seule-fois.md)

## Contexte

L'ADR 0018 limitait la lecture « Master + » à 60 % des appels de Riot, sous les 70 % de la recherche des spécialistes, pour que celle-ci passe devant.

Une fois en ligne, la recherche des spécialistes n'a jamais laissé de place : avec tous les matchups déjà ouverts, elle tourne sans arrêt et garde les appels autour de 70 %. En 20 minutes, la lecture « Master + » n'a lu que 43 parties.

Au même lancement, la liste des joueurs Master a été lue avant que le classement les reconnaisse : vide, elle était gardée une heure, et les 43 parties ont été notées comme lues sans garder personne.

## Décision

- **Même part pour les deux lectures** : la lecture « Master + » peut, elle aussi, utiliser jusqu'à 70 % des appels. Les deux boucles avancent chacune à leur tour ; les 30 % restants restent gardés pour les objets du matchup affiché et les joueurs suivis.
- **Aucune lecture sans joueur Master connu** : tant que la liste est vide, elle est relue à chaque tour et rien n'est demandé à Riot.
- **Les parties lues sans garder personne sont oubliées** par une migration, pour être relues.

## Conséquences

- La recherche des spécialistes avance environ deux fois moins vite tant que la première lecture « Master + » n'est pas finie.
- Les objets du matchup affiché gardent leur réserve et s'affichent toujours sans attendre.
