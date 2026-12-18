# Charte graphique · Nocturne

Style retenu pour RecallStats : **Nocturne**, sombre et minimaliste ([ADR 0004](../decisions/0004-style-graphique-nocturne.md)).
Aperçu : [propositions-style.html#nocturne](propositions-style.html#nocturne).

## Principes

1. **Se faire oublier.** L'application est regardée du coin de l'œil, à côté d'un jeu sombre : fond sombre, peu de couleurs, pas d'effet lumineux.
2. **Un seul accent.** Le violet sert à guider (action principale, filtre actif). Il n'est jamais décoratif.
3. **Les chiffres d'abord.** Rang, LP et pourcentages sont les éléments les plus grands et les plus contrastés.
4. **Des surfaces, pas des bordures.** Les blocs se distinguent par leur fond, pas par des traits.
5. **Jamais la couleur seule.** Victoire et défaite sont toujours écrites (« V », « D », « Victoire », « Défaite ») en plus du vert et du rouge ; un palier a toujours son nom et son emblème à côté de sa couleur.

## Couleurs

Les noms de la colonne « Variable » sont ceux à utiliser dans le code (variables CSS).

| Rôle | Variable | Valeur | Usage |
|---|---|---|---|
| Fond | `--color-bg` | `#0e1014` | fond de l'application |
| Surface | `--color-surface` | `#16191f` | cartes, panneaux |
| Surface 2 | `--color-surface-2` | `#1d2129` | éléments dans une carte : notes, champs, pistes de barres |
| Texte | `--color-text` | `#e8eaf0` | texte principal, chiffres |
| Texte secondaire | `--color-text-muted` | `#8b91a1` | libellés, dates, aides |
| Accent | `--color-accent` | `#8b7bff` | action principale, filtre actif, focus |
| Accent 2 | `--color-accent-2` | `#5eead4` | indicateur « Partie en cours », notes libres |
| Victoire | `--color-win` | `#4ade80` | victoires, gains de LP |
| Défaite | `--color-loss` | `#f87171` | défaites, pertes de LP, erreurs |

Règles :

- Le texte sur un bouton ou un filtre actif (fond accent) utilise la couleur de **fond** (`--color-bg`).
- Pas d'autre couleur sans passer par cette charte (et la mettre à jour).
- Le logo est une colonne de lumière qui monte d'un tourbillon couché au sol, dans l'esprit du retour à la base, dessiné pour l'application (`frontend/public/logo.svg`). Il a ses propres bleus, des dégradés et un liseré bleu nuit qui garde sa forme sur fond clair ; il est sans fond. C'est le seul élément en dégradé. Icônes tirées du SVG : `desktop/build/icon.ico` (application et installeur, de 16 à 256 px) et `frontend/public/favicon.ico` (onglet).

## Typographie

Police unique : **Inter** (repli : `system-ui, sans-serif`). Chiffres en `font-variant-numeric: tabular-nums` pour qu'ils restent alignés.

| Usage | Taille | Graisse |
|---|---|---|
| Titre de page | 28 px | 700 |
| Titre de carte | 15 px | 700 |
| Libellé de section (en capitales, espacement 0,1 em) | 13 px | 600 |
| Grand chiffre (pourcentage, rang) | 22 à 34 px | 700 |
| Texte courant | 14 px | 400 |
| Texte secondaire, dates | 12 px | 400 |

## Formes et espacements

| Élément | Valeur |
|---|---|
| Rayon des cartes, boutons, champs | `14px` (`--radius`) |
| Rayon des filtres et des barres | arrondi complet (`999px`) |
| Espacement de base | multiples de 4 px : 4, 8, 12, 16, 20, 24, 32 |
| Marge intérieure d'une carte | 20 px |
| Écart entre cartes | 16 px |
| Ombre des cartes | `0 1px 0 rgba(255,255,255,.04) inset, 0 8px 24px rgba(0,0,0,.25)` |
| Bordures | aucune, sauf le contour de l'application |

## Composants

| Composant | Règles |
|---|---|
| **Bouton principal** | fond accent, texte couleur fond, graisse 600. Une seule action principale par écran ou par carte. |
| **Bouton secondaire** | fond transparent, texte principal, contour discret. Pour « Ignorer », « Actualiser », « Annuler ». |
| **Filtre** (période, file, affichage) | pastille arrondie ; active = fond accent, texte couleur fond. |
| **Carte du compte** | bandeau de 96 px en haut de la carte : illustration du champion le plus joué, assombrie vers le bas, ou fond surface 2 sans partie ; icône de profil ronde de 88 px qui chevauche le bandeau, contour accent, niveau en pastille sous l'icône (initiale sans icône) ; Riot ID en grand, tag en secondaire ; historique « Suivi depuis le … · N parties enregistrées · N notes » en texte secondaire de 13 px. Sous 720 px, « Changer de compte » passe sous l'icône. |
| **Carte de rang** | libellé de file en capitales, emblème du palier (`models/paliers.ts`), ou un tiret dans un rond si non classé, rang en grand, LP en secondaire, puis « 40 V · 35 D · 53,3 % » et la barre victoires/défaites. « Non classé » en texte secondaire. |
| **Mes parties** | une seule carte pour le tableau par rôle et les dernières parties, avec un seul choix du type de partie dans son entête (Solo/Duo par défaut) ; un libellé de section sépare les deux. |
| **Mes champions** | carte sous les cartes de rang : tableau Champion (portrait rond de 32 px et nom en gras), Parties, V / D (victoire / défaite), % victoires en gras aligné à droite ; en-têtes en texte secondaire de 12 px, lignes séparées par un filet surface 2. 5 lignes, puis « Voir plus » (bouton secondaire) en ajoute 5. Choix du type de partie dans l'entête (Solo/Duo par défaut). Sous 560 px, la colonne V / D disparaît. |
| **Tableau par rôle** | Top → Support, nombre de parties, barre accent, pourcentage aligné à droite ; un rôle non joué garde sa barre vide, avec « 0 partie » et « -- % » en texte secondaire. |
| **Courbe du rang** | ligne de 2 px à la couleur du palier traversé (`models/paliers.ts`), aire à 14 % d'opacité, un seul rond sur le rang actuel ou le point survolé ; emblèmes et noms des paliers sur l'axe, ou des divisions quand la courbe traverse un ou deux paliers ; en affichage par partie, chaque partie a la même largeur ; en affichage par jour, chaque jour du calendrier a la même largeur, joué ou non ; sous la courbe, une bande par jour (par semaine, « 12/01 », ou par mois, « janv. », au-delà de 16 jours), grisée une fois sur deux, avec son nom (« lun 12 ») quand il a la place ; rang actuel au-dessus, même sans courbe (« Non classé » au besoin), et record de la période ; infobulle sur fond surface 2. |
| **Partie** (liste) | fond surface 2, barre de 4 px à gauche (victoire ou défaite) ; résultat, puis mode de jeu et ancienneté, puis LP avec leur flèche ; score, CS et durée ; objets et dix champions en icônes de 30 px, sur deux rangées à la même hauteur. Le champion du joueur est rond avec un contour accent, les autres icônes sont carrées. |
| **Objets d'un matchup** | trois pastilles sur une seule ligne, « Mes objets », « Spécialistes », « Master + », resserrées sous 420 px ; sous le compteur, pendant la lecture « Master + », une barre accent de 4 px (320 px au plus) et « Lecture des parties Master + : 35 % » en texte secondaire. Une carte par build ou par objet, fond surface 2 ; nom, popularité en gras, nombre de parties et taux de victoires toujours en texte principal. À partir de 10 parties, la carte est teintée d'accent avec un contour accent, et la légende dit « En violet : au moins 10 parties » ; sans aucune carte fiable, la légende prévient que tous les chiffres sont à prendre avec prudence. Avant les trois premiers objets, « Objet de départ » : trois choix côte à côte, comme les autres places (premier achat de la partie, hors potions et balises). |
| **Mes parties d'un matchup** | carte « Mes parties contre X » sous les notes, 5 parties puis « Voir 5 de plus ». Chaque ligne en miroir, fond surface 2 et barre de 4 px à gauche (victoire ou défaite) : mon portrait rond de 44 px (contour accent), mon score en gras puis « · 210 CS » et mes objets de 24 px ; au centre « Défaite · 34:02 » (résultat en couleur, durée en texte principal), les deux équipes de 24 px sur une ligne séparées par « VS », la mienne d'abord, puis « Solo/Duo · il y a 3 j » ; à droite le reflet exact (« 185 CS · » puis le score, objets alignés à droite) contre son portrait (contour défaite). Les contours dans les équipes sont dessinés à l'intérieur de l'icône. Sous 620 px de carte, le face-à-face passe au-dessus et le centre en dessous. |
| **Matchup** | deux portraits ronds de 84 px séparés par « VS » ; l'adversaire a un contour défaite. |
| **Liste de matchups** | une ligne par matchup, fond surface 2 ; deux portraits ronds de 36 px qui se chevauchent, nom, rôle et notes en texte secondaire, barre accent, nombre de parties, pourcentage aligné à droite. Toute la ligne ouvre le matchup. |
| **Note** | fond surface 2, pastille de couleur à gauche (défaite, victoire ou accent 2 pour une note libre), entête « 11/12/2026 · Défaite » en texte secondaire. |
| **Champ texte** | fond surface 2, compteur « 120 / 500 » en texte secondaire sous le champ, contour accent au focus. |
| **Message d'erreur** | texte défaite, 12 px, sous l'élément concerné ou à côté du bouton (ex. « La mise à jour a échoué »). |
| **En-tête** | barre de 52 px, filet surface 2 en bas ; dans l'application PC, elle remplace la barre de titre de Windows (on tire la fenêtre par elle, Windows y dessine réduire, agrandir et fermer à droite). Logo, nom, puis onglets soulignés de 2 px accent quand ouverts. À droite : le compte (pseudo sans tag, icône ronde de 32 px contour accent, niveau en pastille dessous ; initiale sans icône), qui mène à la page Compte et se souligne comme un onglet quand elle est ouverte ; puis mise à jour et paramètres en icônes de 38 px. Sous 860 px, le nom et le pseudo disparaissent. |
| **Débrief de partie** | page sur toute la largeur de la fenêtre, ouverte d'elle-même quand Riot publie la partie terminée ; onglet « Débrief » avec pastille accent tant qu'il attend. Bandeau : portraits de 52 px (contour moi / adverse), « Débrief de partie · il y a … » en libellé de section, titre « X contre Y », résultat en victoire / défaite ; à droite, cases surface 2 Score, CS (écart en victoire / défaite), Durée, LP. En dessous, deux colonnes (1,55 / 1) : évaluation à gauche, historique du matchup à droite ; une seule colonne sous 900 px. Évaluation : critères par groupe (Phase de lane, Combat, Fin de partie, Ressenti), une ligne chacun : nom (précision en secondaire dessous), case « 0 » puis cinq segments de 12 px, valeur « 3 / 5 » avec « × » pour effacer, ou « Non noté » en italique secondaire ; segments accent, accent 2 pour le plaisir de jeu ; une note proposée d'après la partie est en accent à 45 % tant que le joueur n'y touche pas, et sa raison s'écrit à droite en texte secondaire de 13 px. À droite, carte « Historique du matchup » : « 3 débriefs · 2 victoires · 1 défaite », puis une barre de 8 px par critère (accent, accent 2 pour le plaisir de jeu) et sa moyenne « 2,7 » ou « -- » ; « Premier débrief sur ce matchup » sans débrief. Dessous, carte « Débriefs précédents », du plus récent au plus ancien : « 12/12 · Victoire · 7 / 3 / 9 » en texte secondaire de 12 px (résultat en victoire / défaite, score en texte), le point clé, puis « Plaisir de jeu » en cinq mini-barres accent 2 et « 4 / 5 », seulement s'il est noté. Point clé à retenir facultatif, 500 caractères, puis « Ignorer » et « Enregistrer le débrief ». |
| **Fiche d'un matchup** | même page hors partie (« Préparer un matchup ») et pendant la partie, sur toute la largeur. Bandeau comme le débrief : portraits, « Matchup · Top » (ou « Partie en cours · Top »), « X contre Y » ; cases Parties, Victoires (taux orange de 49 à 51 %, victoire au-dessus, défaite en dessous ; « 7 V » en victoire et « 5 D » en défaite), Score moyen à une décimale, Écart de CS à 15 min (en victoire / défaite) ; « -- » sans donnée. Dessous, objets à gauche et notes à droite (1,55 / 1), puis « Mes parties contre … » centré, 1180 px au plus. Pendant la partie, « Changer d'adversaire » au-dessus de la fiche. À droite : l'historique du matchup (comme sur le débrief, sans titre en double), puis « Notes et débriefs » avec le nombre de notes, 5 notes puis « Voir 5 de plus » ; une note de partie ajoute son score après le résultat et le plaisir de jeu en mini-barres accent 2 ; la saisie d'une note libre est dessous, sauf pendant la partie. |
| **Bouton de mise à jour** | icône de téléchargement de 38 px dans l'en-tête, seulement dans l'application PC ; elle tourne pendant la recherche. Le résultat s'affiche en bulle surface 2 sous l'icône, texte secondaire de 12 px (défaite en cas d'échec), effacé après 10 s. Quand une version est prête, il devient le bouton principal « Version X prête · Redémarrer » (pas de bandeau), réduit à « Redémarrer » sous 860 px. |
| **Plan des écrans** (Paramètres) | un bouton par écran, à sa place et à ses proportions sur le bureau Windows ; choisi = fond accent, texte couleur fond. |
| **Indicateur de partie** | pastille accent 2 suivie de « Partie en cours · Solo/Duo · Mid » en capitales. |

## États et accessibilité

- **Focus clavier** : contour de 2 px couleur accent, décalé de 1 px, sur tout élément interactif.
- **Survol** : éclaircir légèrement la surface ; ne jamais changer la taille.
- **Désactivé** : opacité 40 %, curseur par défaut.
- **Contrastes** : le texte principal et le texte secondaire restent lisibles sur toutes les surfaces (ratio d'au moins 4,5:1).

## Images

- Portraits de champions, emblèmes de rang et icônes d'objets viennent de **Data Dragon** (Riot), dans des cadres ronds ; carrés aux coins arrondis dans la liste des parties, où les icônes sont serrées.
- Aucun logo Riot ou League of Legends dans l'interface, et rien qui imite l'interface officielle du jeu.
