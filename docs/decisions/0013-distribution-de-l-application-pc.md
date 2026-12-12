# 0013. Distribution de l'application PC par les releases GitHub

- **Date** : 12/12/2026
- **Statut** : Acceptée
- **Précise** : [ADR 0010](0010-detection-de-partie-par-l-application-electron.md), qui faisait ouvrir le front par son adresse

## Contexte

L'API est hébergée sur le Raspberry Pi, mais pas le front ([ADR 0011](0011-hebergement-de-l-api-sur-le-raspberry-pi.md)). Le joueur doit pouvoir télécharger l'application simplement, et elle doit se mettre à jour seule, comme Discord.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Fichiers servis par le Pi | tout au même endroit | hébergement à écrire et à surveiller, dépend de la connexion du Pi |
| Microsoft Store | signature et mises à jour fournies | compte, validation, délais |
| **Releases GitHub, electron-builder et electron-updater** | gratuit, dépôt public, historique des versions, mise à jour prise en charge par la bibliothèque | application non signée |

## Décision

- **electron-builder** fabrique un installeur Windows (NSIS), installé pour l'utilisateur courant, sans droits administrateur. Une livraison sur `main` le publie sur les **releases GitHub**.
- **Le front est livré dans l'application.** Elle l'affiche à l'adresse interne `app://recallstats` et transmet elle-même les appels `/api/…` à `https://recallstats-api.tradia.tech`. Pour la page, tout vient de la même adresse : pas de CORS à ouvrir sur l'API. En développement, l'application ouvre toujours `http://localhost:4200`.
- La version est `0.1.N`, où N est le numéro d'exécution du workflow : elle augmente à chaque publication, sans intervention.
- **electron-updater** cherche une nouvelle version à l'ouverture puis toutes les heures, la télécharge, et l'installe à la fermeture ou sur demande, **jamais pendant une partie**.
- Les scénarios d'installation et de mise à jour ne passent pas par l'API : ils sont joués par **Cucumber.js** dans `desktop/`, et publiés sur une seconde page de la Living Doc.

## Conséquences

- L'application n'est **pas signée** : Windows affiche un avertissement à la première installation. Un certificat est payant.
- Sans signature, la confiance repose sur GitHub : qui peut publier une release peut faire installer ce qu'il veut. Le compte GitHub doit être protégé par une double authentification.
- Une application ancienne peut parler à une API plus récente : l'API doit rester compatible avec la version précédente, le temps que tout le monde se mette à jour.
- La première version s'installe à la main.
