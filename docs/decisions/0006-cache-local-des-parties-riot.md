# 0006. Cache local des parties et du classement Riot

- **Date** : 11/12/2026
- **Statut** : Acceptée

## Contexte

US-1.2 affiche les victoires et les défaites sur une période : la saison en cours, les 30 derniers jours, ou entre deux dates. Riot ne fournit directement que le bilan de la saison (League-v4). Pour une autre période, il faut lister les parties classées (Match-v5), puis lire chaque partie pour savoir si elle est gagnée : **un appel par partie**.

Une clé de développement Riot est limitée à 20 appels par seconde et **100 appels toutes les 2 minutes**. Par ailleurs, quand Riot ne répond pas, l'application doit continuer d'afficher les dernières statistiques connues.

## Options envisagées

| Option | Avantages | Inconvénients |
|---|---|---|
| Tout redemander à Riot à chaque affichage | aucun stockage | un appel par partie à chaque fois : la limite est vite atteinte, et rien à montrer quand Riot est en panne |
| Cache en mémoire | simple | perdu à chaque relance de l'application |
| **Cache dans la base SQLite locale** | chaque partie n'est lue qu'une fois, données gardées d'un lancement à l'autre, réutilisables par les stats par rôle (US-1.3) et l'évolution du rang (US-1.4) | une première synchronisation longue si beaucoup de parties |

## Décision

- Le **dernier classement connu** de chaque file (rang, LP, bilan de la saison) et chaque **partie classée déjà lue** (résultat, remake, rôle, champion, date de fin) sont gardés dans la base SQLite locale ([ADR 0005](0005-base-locale-sqlite.md)).
- À chaque affichage, l'API relit le classement (1 appel) et la liste des parties de la période (1 appel par tranche de 100 parties), puis **seulement les parties encore inconnues**.
- Les appels à Riot passent par une stratégie de résilience : en cas de quota dépassé (429), elle attend le délai indiqué par Riot (`Retry-After`) avant de réessayer.
- Si Riot ne répond pas, l'API renvoie les dernières statistiques connues, en signalant que la mise à jour a échoué.
- En attendant la détection de fin de partie par Electron (EPIC-02), le front redemande les statistiques **toutes les 2 minutes** ; c'est ce qui couvre « mise à jour après chaque partie ».

## Conséquences

- Le premier chargement d'une longue période peut prendre une à deux minutes avec une clé de développement ; ensuite, il est immédiat.
- Une partie gardée en local n'est plus jamais relue chez Riot : si Riot la corrige après coup, la correction n'est pas vue (cas très rare).
- Le bilan de la saison vient de League-v4 et non des parties locales : il reste exact même si l'application n'a pas vu toutes les parties.
- La vérification toutes les 2 minutes sera remplacée par la vraie détection de fin de partie avec Electron.
