import { Champion, LaneRole } from '../../../core/partie/live-game';

/** Résultat du joueur sur un matchup, pour une liste. */
export interface MatchupSummary {
  champion: Champion;
  opponent: Champion;
  role: LaneRole;
  roleLabel: string;
  games: number;
  wins: number;
  winRate: number;
  notesCount: number;
}

/** Vue d'ensemble des matchups du joueur (`GET /api/matchups/overview`). */
export interface MatchupOverview {
  mostPlayed: MatchupSummary[];
  hasMore: boolean;
  difficult: MatchupSummary[];
  strengths: MatchupSummary[];
}
