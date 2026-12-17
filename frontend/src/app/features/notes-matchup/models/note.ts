import { Champion, LaneRole } from '../../../core/partie/live-game';

/** Longueur maximale d'une note, la même que côté API. */
export const LONGUEUR_MAX = 500;

/** Note d'un matchup (`GET /api/matchup-notes`). */
export interface MatchupNote {
  id: number;
  heading: string;
  win: boolean | null;
  text: string;
  /** Score de la partie notée ; `null` pour une note libre. */
  score?: string | null;
  /** Plaisir de jeu du débrief de la partie, s'il est noté. */
  enjoyment?: number | null;
}

/** Matchup dans un rôle. */
export interface MatchupRef {
  championId: string;
  opponentId: string;
  role: LaneRole;
}

/** Partie récente, avec sa note si elle existe. */
export interface RecentGame {
  matchId: string;
  date: string;
  queueLabel: string;
  champion: Champion;
  opponent: Champion;
  role: LaneRole;
  roleLabel: string;
  win: boolean;
  note: MatchupNote | null;
}
