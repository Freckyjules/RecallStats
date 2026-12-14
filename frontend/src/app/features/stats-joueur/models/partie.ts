import { MatchQueue } from './role-stats';

/** Image du jeu, avec son nom français. */
export interface Icone {
  name: string;
  imageUrl: string;
}

/** Champion d'une partie. */
export interface ChampionPartie extends Icone {
  id: string;
}

/** Détail d'une partie. */
export interface DetailPartie {
  kills: number;
  deaths: number;
  assists: number;
  creepScore: number;
  killParticipation: number;
  durationSeconds: number;
  items: Icone[];
  keystone: Icone | null;
  summonerSpells: Icone[];
  blueTeam: ChampionPartie[];
  redTeam: ChampionPartie[];
}

/** Partie de la liste. */
export interface Partie {
  matchId: string;
  gameEndAt: string;
  queueLabel: string;
  win: boolean;
  isRemake: boolean;
  /** La partie compte pour le classement : sa ligne de LP est affichée. */
  hasLeaguePoints: boolean;
  /** `null` si le rang n'a pas été relevé juste avant et juste après. */
  leaguePointsChange: number | null;
  champion: ChampionPartie;
  opponent: ChampionPartie | null;
  role: string | null;
  /** `null` si Riot ne l'a pas donné. */
  details: DetailPartie | null;
}

/** Dernières parties du compte suivi (`GET /api/games`). */
export interface ListeParties {
  games: Partie[];
  hasMore: boolean;
  hasMissingDetails: boolean;
}

/** Type de partie montré dans la liste ; `null` pour tous. */
export type FiltreParties = MatchQueue | null;
