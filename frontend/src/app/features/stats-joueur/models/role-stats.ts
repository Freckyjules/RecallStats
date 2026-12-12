import { PlayerStatsQuery, StatsPeriod } from './player-stats';

/** Type de partie compté. */
export type MatchQueue = 'SoloDuo' | 'Flex' | 'Normal';

/** Bilan d'un rôle (`GET /api/role-stats`) ; `games` à 0 signifie « Aucune partie ». */
export interface RoleStatsRow {
  role: 'Top' | 'Jungle' | 'Mid' | 'Adc' | 'Support';
  roleLabel: string;
  games: number;
  wins: number;
  winRate: number;
}

/** Stats par rôle, de Top à Support. */
export interface RoleStats {
  queue: MatchQueue;
  period: StatsPeriod;
  roles: RoleStatsRow[];
}

/** Stats demandées ; la période est celle des statistiques. */
export interface RoleStatsQuery extends PlayerStatsQuery {
  queue: MatchQueue;
}
