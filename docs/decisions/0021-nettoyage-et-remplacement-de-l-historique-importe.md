# 0021. Nettoyage et remplacement de l'historique importé

- **Date** : 19/12/2026
- **Statut** : Acceptée, remplace la règle d'ajout de l'[ADR 0020](0020-import-de-l-historique-depuis-leagueofgraphs.md)

## Contexte

Les premiers imports donnaient une courbe fausse : LeagueOfGraphs note chaque changement en deux points collés (ancien rang, puis nouveau), et ses relevés contiennent des allers-retours impossibles (Bronze I, Fer I, Bronze I en quelques minutes). L'ADR 0020 n'ajoutait jamais rien à un import déjà fait : impossible de le corriger.

## Décision

- Un relevé importé est marqué comme tel (`IsImported`).
- Un nouvel import **remplace** les relevés importés de la file. Les relevés de l'application ne sont jamais touchés, et l'import s'arrête toujours avant le premier d'entre eux.
- À l'import, seul le second point d'une paire est gardé, et un écart de plus de 150 points suivi d'un retour exact au rang précédent est écarté.

## Conséquences

- La migration marque les relevés déjà importés : ceux ajoutés après un relevé plus récent. Il suffit de relancer l'import pour les corriger.
- Un compte qui n'avait aucun relevé de l'application au premier import n'est pas reconnu par cette règle : ses relevés importés restent.
- Une aberration qui ne revient pas exactement au rang précédent reste sur la courbe.
