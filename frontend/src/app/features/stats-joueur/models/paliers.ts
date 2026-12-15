const EMBLEMES = 'https://raw.communitydragon.org/latest/plugins/rcp-fe-lol-static-assets/global/default/images/ranked-emblem';

/** Partie utile des emblèmes (1280 × 720), entourés de beaucoup de vide : `viewBox` du `<svg>` qui les affiche. */
export const CADRE_EMBLEME = '480 220 320 242';

/** Nombre de points d'un palier sur l'échelle de l'API : quatre divisions de 100 LP. */
export const TAILLE_PALIER = 400;

/** Palier de rang, avec la couleur et l'emblème qui le représentent partout. */
export interface Palier {
  libelle: string;
  couleur: string;
  embleme: string;
}

const palier = (libelle: string, couleur: string, fichier: string): Palier => ({ libelle, couleur, embleme: `${EMBLEMES}/emblem-${fichier}.png` });

/** Paliers tracés sur la courbe, du plus bas au plus haut ; tout ce qui suit Diamant partage la place de Master. */
export const PALIERS: readonly Palier[] = [
  palier('Fer', '#6f6a68', 'iron'),
  palier('Bronze', '#c06a35', 'bronze'),
  palier('Argent', '#8f9bb0', 'silver'),
  palier('Or', '#c08f2e', 'gold'),
  palier('Platine', '#2f9fd0', 'platinum'),
  palier('Émeraude', '#2bab5c', 'emerald'),
  palier('Diamant', '#5b7cf0', 'diamond'),
  palier('Master', '#c94fb4', 'master'),
];

const SOMMET: readonly Palier[] = [palier('Grandmaster', '#c94fb4', 'grandmaster'), palier('Challenger', '#c94fb4', 'challenger')];

/** Palier d'une position sur l'échelle. */
export function palierDuScore(score: number): Palier {
  return PALIERS[Math.min(Math.max(Math.floor(score / TAILLE_PALIER), 0), PALIERS.length - 1)];
}

/** Palier d'un rang écrit en toutes lettres (« Or II », « Challenger ») ; `null` pour « Non classé ». */
export function palierDuRang(rankLabel: string): Palier | null {
  return [...PALIERS, ...SOMMET].find(({ libelle }) => libelle === rankLabel.split(' ')[0]) ?? null;
}
