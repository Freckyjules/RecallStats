# Se connecter au Pi

Le Raspberry Pi (`Pi4Jules`) est le serveur prévu pour héberger RecallStats. On s'y connecte en SSH depuis n'importe où, par un **tunnel Cloudflare** : aucun port n'est ouvert sur la box et son IP publique n'est pas exposée.

## Commande

```powershell
ssh -o "ProxyCommand=cloudflared access ssh --hostname ssh.tradia.tech" jules@ssh.tradia.tech
```

| Morceau | Rôle |
|---|---|
| `ssh` | ouvre une session sur une machine distante |
| `-o "ProxyCommand=…"` | passe par un programme au lieu de joindre la machine directement |
| `cloudflared access ssh --hostname ssh.tradia.tech` | ouvre le tunnel Cloudflare jusqu'au Pi |
| `jules@ssh.tradia.tech` | l'utilisateur du Pi et son adresse |

Pour lancer une seule commande sans ouvrir de session, l'ajouter à la fin entre guillemets (ex. `"hostname"`, qui doit répondre `Pi4Jules`). Pour quitter une session : `exit`.

## Prérequis

- **cloudflared** installé et accessible dans le `PATH` :

  ```powershell
  winget install Cloudflare.cloudflared
  ```

- Une **clé SSH** autorisée sur le Pi. La clé privée (`~/.ssh/id_ed25519`) reste sur le PC : elle ne va **jamais** dans le dépôt.

## Depuis un nouveau PC

1. Créer une clé, si le PC n'en a pas :

   ```powershell
   ssh-keygen -t ed25519
   ```

2. Afficher la clé **publique** :

   ```powershell
   Get-Content ~/.ssh/id_ed25519.pub
   ```

3. Sur le Pi, depuis un PC déjà autorisé, ajouter cette ligne à la fin de `~/.ssh/authorized_keys`.

## Si ça ne marche pas

| Message | Cause probable |
|---|---|
| `CreateProcessW failed error:2` | `cloudflared` n'est pas installé ou pas dans le `PATH` : rouvrir le terminal après l'installation |
| `Permission denied (publickey,password)` | la clé de ce PC n'est pas autorisée sur le Pi |
| `websocket: bad handshake` | le tunnel est arrêté, ou le Pi est éteint |
