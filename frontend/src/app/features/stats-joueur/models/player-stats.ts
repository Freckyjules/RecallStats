/** Période des victoires et défaites, telle qu'attendue par l'API. */
export type StatsPeriod = 'Season' | 'Last30Days' | 'Custom';

/** Statistiques d'une file classée (`GET /api/player-stats`). */
export interface QueueStats {
  queue: 'SoloDuo' | 'Flex';
  queueLabel: string;
  isRanked: boolean;
  tier: string;
  rankLabel: string;
  leaguePoints: number;
  wins: number;
  losses: number;
  games: number;
  winRate: number;
}

/** Statistiques du compte suivi, Solo/Duo puis Flex. */
export interface PlayerStats {
  period: StatsPeriod;
  from: string | null;
  to: string | null;
  updatedAt: string;
  refreshFailed: boolean;
  queues: QueueStats[];
}

/** Période demandée ; `from` et `to` (AAAA-MM-JJ) seulement pour `Custom`. */
export interface PlayerStatsQuery {
  period: StatsPeriod;
  from?: string;
  to?: string;
}
