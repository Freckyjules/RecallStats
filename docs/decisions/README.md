# Décisions d'architecture

Ce dossier garde la trace des **décisions importantes** du projet : ce qu'on a choisi, pourquoi, et ce que ça implique. Chaque décision est un ADR (*Architecture Decision Record*).

Un ADR répond à la question qu'on se pose six mois plus tard : « pourquoi on a fait comme ça ? ».

## Quand écrire un ADR ?

Quand une décision :

- est difficile ou coûteuse à changer plus tard (technologie, architecture, organisation du projet) ;
- a été prise en comparant plusieurs options ;
- surprendrait quelqu'un qui découvre le projet.

Les règles métier ne vont pas ici : elles vont dans les issues (US) et les `.feature`.

## Format

Un fichier par décision : `NNNN-titre-court.md` (numéro sur 4 chiffres, nom en français, minuscules, sans accents, avec des tirets).

```markdown
# NNNN. Titre de la décision

- **Date** : JJ/MM/AAAA
- **Statut** : Proposée | Acceptée | Remplacée par [NNNN](NNNN-…md) | Abandonnée

## Contexte
Le problème à résoudre et les contraintes.

## Options envisagées
Les choix possibles, avec leurs avantages et inconvénients.

## Décision
Ce qu'on a choisi.

## Conséquences
Ce que ça implique, en bien comme en moins bien.
```

## Règles

- Un ADR accepté **ne se modifie pas** : si la décision change, on écrit un nouvel ADR et on passe l'ancien en « Remplacée par … ».
- La numérotation est continue et ne change jamais.

## Liste des décisions

| N° | Décision | Statut |
|---|---|---|
| [0001](0001-application-desktop-electron-angular-aspnet.md) | Application desktop Electron + Angular, back ASP.NET Core | Acceptée |
| [0002](0002-gestion-de-projet-github-et-gherkin.md) | Gestion de projet : épiques et US sur GitHub, Gherkin en français | Acceptée |
| [0003](0003-living-documentation-reqnroll-github-pages.md) | Living Documentation générée par Reqnroll et publiée sur GitHub Pages | Acceptée |
| [0004](0004-style-graphique-nocturne.md) | Style graphique Nocturne | Acceptée |
| [0005](0005-base-locale-sqlite.md) | Base de données locale SQLite avec EF Core | Acceptée |
| [0006](0006-cache-local-des-parties-riot.md) | Cache local des parties et du classement Riot | Acceptée |
| [0007](0007-historique-du-rang-releve-par-l-application.md) | Historique du rang relevé par l'application | Acceptée |
| [0008](0008-lecture-progressive-des-parties-de-la-saison.md) | Lecture progressive des parties de la saison | Acceptée |
| [0009](0009-detection-de-partie-par-l-api-locale-du-jeu.md) | Détection de la partie par l'API locale du jeu, appelée par le back | Remplacée par [0010](0010-detection-de-partie-par-l-application-electron.md) |
| [0010](0010-detection-de-partie-par-l-application-electron.md) | Détection de la partie par l'application Electron | Acceptée |
| [0011](0011-hebergement-de-l-api-sur-le-raspberry-pi.md) | Hébergement de l'API sur le Raspberry Pi | Acceptée |
| [0012](0012-releve-automatique-du-rang-des-joueurs-suivis.md) | Relevé automatique du rang des joueurs suivis | Acceptée |
| [0013](0013-distribution-de-l-application-pc.md) | Distribution de l'application PC par les releases GitHub | Acceptée |
| [0014](0014-compte-affiche-choisi-par-chaque-appareil.md) | Compte affiché choisi par chaque appareil | Acceptée |
| [0015](0015-objets-lus-dans-la-chronologie-des-parties.md) | Objets achetés lus dans la chronologie des parties | Acceptée |
| [0016](0016-parties-des-meilleurs-joueurs-cherchees-a-la-demande.md) | Parties des meilleurs joueurs cherchées à la demande | Remplacée par [0017](0017-parties-des-meilleurs-joueurs-cherchees-sans-limite.md) |
| [0017](0017-parties-des-meilleurs-joueurs-cherchees-sans-limite.md) | Parties des meilleurs joueurs cherchées sans limite, à partir de Diamant I | Acceptée |
| [0018](0018-parties-des-joueurs-master-lues-une-seule-fois.md) | Toutes les parties des joueurs Master et plus, lues une seule fois | Acceptée, part des appels remplacée par [0019](0019-lecture-master-a-parts-egales.md) |
| [0019](0019-lecture-master-a-parts-egales.md) | Lecture « Master + » à parts égales avec la recherche des spécialistes | Acceptée |
| [0020](0020-import-de-l-historique-depuis-leagueofgraphs.md) | Import de l'historique de rang depuis LeagueOfGraphs | Acceptée |
| [0021](0021-nettoyage-et-remplacement-de-l-historique-importe.md) | Nettoyage et remplacement de l'historique importé | Acceptée |
