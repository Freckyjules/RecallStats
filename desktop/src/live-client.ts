import { request } from 'node:https';

/** API locale que le jeu ouvre pendant une partie ; elle n'existe que sur le PC où l'on joue. */
const HOST = '127.0.0.1';
const PORT = 2999;
const PATH = '/liveclientdata/allgamedata';
const TIMEOUT_MS = 3_000;

const CHAMPION_KEY_PREFIX = 'game_character_displayname_';

export type LaneRole = 'Top' | 'Jungle' | 'Mid' | 'Adc' | 'Support';

const ROLES: Readonly<Record<string, LaneRole>> = {
  TOP: 'Top',
  JUNGLE: 'Jungle',
  MIDDLE: 'Mid',
  BOTTOM: 'Adc',
  UTILITY: 'Support',
};

/** Joueur envoyé à l'API. Le Riot ID est vide pour les autres joueurs : il ne quitte pas le PC. */
export interface ObservedPlayer {
  riotId: string;
  championId: string;
  team: string;
  role: LaneRole | null;
}

/** Partie envoyée à l'API (`POST /api/live-game/observation`). */
export interface ObservedGame {
  gameMode: string;
  gameTimeSeconds: number;
  /** `null` en spectateur ou dans un replay. */
  activeRiotId: string | null;
  players: ObservedPlayer[];
}

interface RawPlayer {
  riotId?: string;
  summonerName?: string;
  championName?: string;
  rawChampionName?: string;
  team?: string;
  position?: string;
}

interface RawGame {
  activePlayer?: { riotId?: string; summonerName?: string };
  allPlayers?: RawPlayer[];
  gameData?: { gameMode?: string; gameTime?: number };
}

/** Lit la partie ouverte dans le jeu ; `null` si le jeu est fermé, en chargement ou illisible. */
export async function readGame(fetchGame: () => Promise<string | null> = fetchLocalGame): Promise<ObservedGame | null> {
  const body = await fetchGame();
  if (body === null) {
    return null;
  }

  try {
    return toObservedGame(JSON.parse(body) as RawGame);
  } catch {
    console.warn('Réponse illisible du client de jeu');
    return null;
  }
}

function toObservedGame(raw: RawGame): ObservedGame | null {
  if (!raw.gameData?.gameMode || !raw.allPlayers) {
    return null;
  }

  // L'ancien champ summonerName porte le Riot ID selon les versions du jeu.
  const activeRiotId = raw.activePlayer?.riotId || raw.activePlayer?.summonerName || null;
  return {
    gameMode: raw.gameData.gameMode,
    // Le temps est négatif pendant les toutes premières secondes.
    gameTimeSeconds: Math.max(0, raw.gameData.gameTime ?? 0),
    activeRiotId,
    players: raw.allPlayers.map((player) => {
      const riotId = player.riotId || player.summonerName || '';
      return {
        riotId: activeRiotId !== null && riotId.toLowerCase() === activeRiotId.toLowerCase() ? riotId : '',
        championId: championId(player),
        team: player.team ?? '',
        role: ROLES[player.position ?? ''] ?? null,
      };
    }),
  };
}

/** `championName` est traduit dans la langue du jeu ; `rawChampionName` porte l'identifiant stable. */
function championId(player: RawPlayer): string {
  const raw = player.rawChampionName ?? '';
  return raw.toLowerCase().startsWith(CHAMPION_KEY_PREFIX) ? raw.slice(CHAMPION_KEY_PREFIX.length) : (player.championName ?? '');
}

/** Jeu fermé, en chargement ou trop lent : c'est la situation normale entre deux parties, pas une erreur. */
function fetchLocalGame(): Promise<string | null> {
  return new Promise((resolve) => {
    const call = request(
      {
        host: HOST,
        port: PORT,
        path: PATH,
        timeout: TIMEOUT_MS,
        // Le jeu signe son API avec un certificat propre à Riot, inconnu de Windows ; l'adresse est toujours celle de ce PC.
        rejectUnauthorized: false,
      },
      (response) => {
        const chunks: Buffer[] = [];
        response.on('data', (chunk: Buffer) => chunks.push(chunk));
        response.on('error', () => resolve(null));
        response.on('end', () => resolve(response.statusCode === 200 ? Buffer.concat(chunks).toString('utf8') : null));
      },
    );
    call.on('timeout', () => call.destroy(new Error('Le jeu ne répond pas.')));
    call.on('error', () => resolve(null));
    call.end();
  });
}
