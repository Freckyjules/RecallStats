# Publier l'application PC

L'application PC est un installeur Windows, publié sur les releases GitHub à chaque livraison de `dev` sur `main` ([ADR 0013](../decisions/0013-distribution-de-l-application-pc.md)). Rien n'est à faire à la main.

```
main → GitHub Actions → release GitHub → les applications installées se mettent à jour
```

## Télécharger et installer

1. Ouvrir https://github.com/Freckyjules/RecallStats/releases/latest et télécharger `RecallStats-Setup.exe`.
2. Le lancer. Windows affiche « Windows a protégé votre ordinateur », car l'application n'est pas signée : **Informations complémentaires**, puis **Exécuter quand même**.
3. RecallStats s'ouvre, avec une icône sur le bureau et dans le menu Démarrer.

## Mise à jour

L'application cherche une nouvelle version à son ouverture, puis toutes les heures, et la télécharge seule. Le bouton en haut à droite devient alors « Version X prête · Redémarrer » ; sinon, elle s'installe à la fermeture. Rien ne se passe pendant une partie. Le bouton **Vérifier les mises à jour**, en haut à droite, lance une recherche tout de suite.

Retirer une version défectueuse ne suffit pas : les applications ne reviennent jamais en arrière. Corriger, puis livrer une nouvelle version.

## Fabriquer l'installeur sur son PC

```powershell
npm --prefix frontend run build
```

```powershell
npm --prefix desktop run dist
```

L'installeur est dans `desktop/release/`. Rien n'est publié. Pour essayer l'application installée sur une autre API, définir `RECALLSTATS_SERVER` avant de la lancer.

## Les fichiers

| Fichier | Rôle |
|---|---|
| `desktop/electron-builder.yml` | contenu et réglages de l'installeur |
| `desktop/src/app-content.ts` | affiche le front livré et transmet les appels à l'API |
| `desktop/src/update-manager.ts` | cherche et propose les mises à jour |
| `desktop/src/window-settings.ts` | retient l'écran et l'affichage choisis dans les Paramètres (`fenetre.json`, dans le dossier de données de l'application) |
| `.github/workflows/release-app.yml` | fabrique et publie |

## Tests

`npm --prefix desktop test` lance les tests unitaires, puis les scénarios `@US-4.2` et suivants avec Cucumber.js. Les scénarios sont aussi publiés sur https://freckyjules.github.io/RecallStats/application-pc.html.
