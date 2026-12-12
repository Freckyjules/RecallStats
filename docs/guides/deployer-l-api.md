# Déployer l'API

L'API tourne sur le Raspberry Pi, dans un conteneur Docker géré par Portainer ([ADR 0011](../decisions/0011-hebergement-de-l-api-sur-le-raspberry-pi.md)). Une fois l'installation faite, chaque livraison de `dev` sur `main` la met à jour toute seule.

```
main → GitHub Actions → image sur GHCR → webhook Portainer → conteneur sur le Pi
```

| Fichier | Rôle |
|---|---|
| `backend/src/RecallStats.Api/Dockerfile` | construit l'image |
| `.github/workflows/deploy-api.yml` | la publie et prévient Portainer |
| `deploy/api/docker-compose.yml` | décrit le conteneur, son volume et sa clé |

## Première installation

1. **Livrer `dev` sur `main`** : le workflow « Déploiement API » publie la première image. Son étape « Mise à jour du Pi » échoue, c'est normal : le webhook n'existe pas encore.
2. **Rendre l'image publique**, une seule fois : sur GitHub, page du paquet `recallstats-api` > *Package settings* > *Change visibility*. Le dépôt public ne suffit pas, c'est un réglage séparé.
3. **Portainer > Stacks > Add stack > Repository** :
   - nom : `recallstats-api` ;
   - dépôt : `https://github.com/Freckyjules/RecallStats`, sans authentification ;
   - référence : `refs/heads/main` ;
   - **Compose path** : `deploy/api/docker-compose.yml` (la valeur affichée par défaut, `docker-compose.yml`, ne marche pas) ;
   - variable d'environnement : `RIOT_API_KEY` ;
   - *GitOps updates* : activé, mécanisme **Webhook**.
4. Déployer, puis copier l'adresse du webhook.
5. **Donner l'adresse du webhook à GitHub**, en remplaçant l'adresse locale du Pi par `https://deploy.tradia.tech`, déjà ouvert pour Tradia : GitHub ne peut pas joindre le réseau local. La commande demande la valeur, sans l'afficher dans l'historique :

   ```powershell
   gh secret set DEPLOY_API_WEBHOOK_URL --repo Freckyjules/RecallStats
   ```

6. Vérifier toute la chaîne à la livraison suivante. Portainer ne redéploie que si `main` a un **nouveau commit** : relancer le workflow à la main republie l'image sans redémarrer le conteneur.

## Vérifier

Depuis une session sur le Pi ([Se connecter au Pi](se-connecter-au-pi.md)) :

```bash
docker logs --tail 20 recallstats-api
curl http://127.0.0.1:8082/api/tracked-account/regions
```

La seconde commande doit répondre la liste des serveurs.

## Changer la clé Riot

Portainer > Stacks > `recallstats-api` : modifier `RIOT_API_KEY`, puis redéployer. Sans clé, la stack refuse de démarrer et le dit.

## Revenir en arrière

Chaque image porte aussi le SHA de son commit. Remplacer `latest` par ce SHA dans `deploy/api/docker-compose.yml`, puis livrer. Attention : une migration de base déjà appliquée n'est pas annulée.

## Exposer l'API sur Internet

À faire une seule fois, une fois l'API vérifiée sur le Pi. Elle est en accès libre : c'est un choix assumé (ADR 0011).

1. Sur le Pi, ajouter ces lignes dans `/etc/cloudflared/config.yml`, **avant** la dernière règle (`http_status:404`) :

   ```yaml
     - hostname: recallstats-api.tradia.tech
       service: http://localhost:8082
   ```

2. Vérifier le fichier, créer l'adresse, puis relancer le tunnel :

   ```bash
   cloudflared tunnel --config /etc/cloudflared/config.yml ingress validate
   cloudflared tunnel route dns de5fcacf-032a-4680-af22-47d71cce3b57 recallstats-api.tradia.tech
   sudo systemctl restart cloudflared
   ```

   Le redémarrage coupe quelques secondes Tradia et la connexion SSH, qui passent par le même tunnel.

3. Depuis le PC, `https://recallstats-api.tradia.tech/api/tracked-account/regions` doit répondre la liste des serveurs.
