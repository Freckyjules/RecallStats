/** Lecture de l'historique de rang dans la page d'un profil LeagueOfGraphs (ADR 0020). Sans Electron, pour être testé. */

export const RANK_SITE = 'https://www.leagueofgraphs.com';

/** Joueur dont on lit l'historique. */
export interface ImportPlayer {
  riotId: string;
  region: string;
}

/** Rang daté, au format attendu par `POST /api/rank-history/import`. */
export interface ImportedRank {
  queue: 'SoloDuo' | 'Flex';
  tier: string;
  division: string;
  leaguePoints: number;
  recordedAt: string;
}

/** La page envoie ce qu'elle veut : le joueur est vérifié avant de construire une adresse. */
export function isImportPlayer(value: unknown): value is ImportPlayer {
  const player = value as Partial<ImportPlayer> | null | undefined;
  return (
    typeof player?.riotId === 'string' && /^[^#/\\?]+#[^#/\\?]+$/.test(player.riotId) && typeof player.region === 'string' && /^[A-Za-z]+$/.test(player.region)
  );
}

export function profileUrl({ riotId, region }: ImportPlayer): string {
  const [name = '', tag = ''] = riotId.split('#');
  const slug = `${encodeURIComponent(name)}-${encodeURIComponent(tag)}`.replaceAll('%20', '+');
  return `${RANK_SITE}/fr/summoner/${region.toLowerCase()}/${slug}`;
}

/** La fenêtre reste sur le site : une publicité ne doit pas l'emmener ailleurs. */
export function isRankSiteUrl(url: string): boolean {
  return URL.parse(url)?.origin === RANK_SITE;
}

const QUEUES: Record<string, ImportedRank['queue']> = { '1': 'SoloDuo', '2': 'Flex' };
const TIERS = new Set(['IRON', 'BRONZE', 'SILVER', 'GOLD', 'PLATINUM', 'EMERALD', 'DIAMOND', 'MASTER', 'GRANDMASTER', 'CHALLENGER']);
const DIVISIONS = new Set(['IV', 'III', 'II', 'I']);

/** Valeur d'une déclaration `const nom = {…};` écrite dans un script de la page. Lue comme du JSON, jamais exécutée. */
function declaration(script: string, name: string): Record<string, unknown> | null {
  const match = new RegExp(`const ${name}\\s*=\\s*(\\{.*\\});[ \\t]*(?://[^\\r\\n]*)?(?:\\r?\\n|$)`).exec(script);
  try {
    return match?.[1] ? (JSON.parse(match[1]) as Record<string, unknown>) : null;
  } catch {
    return null;
  }
}

/** Rangs lus dans les scripts de la page ; vide tant que la page du profil n'est pas affichée. */
export function readRanks(scripts: string[]): ImportedRank[] {
  return scripts.flatMap((script) => {
    // Le graphique dessiné par le script dit de quelle file il s'agit.
    const queue = QUEUES[/graphDD(\d)/.exec(script)?.[1] ?? ''];
    const points = declaration(script, 'lpData');
    const ranks = declaration(script, 'rankData');
    if (!queue || !points || !ranks) {
      return [];
    }
    return Object.entries(points).flatMap(([time, leaguePoints]) => {
      const rank = ranks[time] as { slug?: unknown; rankStr?: unknown } | undefined;
      const tier = String(rank?.slug ?? '').toUpperCase();
      // À partir de Master il n'y a pas de division : Riot l'écrit « I ».
      const division = DIVISIONS.has(String(rank?.rankStr)) ? String(rank?.rankStr) : 'I';
      const recordedAt = new Date(Number(time));
      if (!TIERS.has(tier) || !Number.isInteger(leaguePoints) || (leaguePoints as number) < 0 || Number.isNaN(recordedAt.getTime())) {
        return [];
      }
      return [{ queue, tier, division, leaguePoints: leaguePoints as number, recordedAt: recordedAt.toISOString() }];
    });
  });
}
