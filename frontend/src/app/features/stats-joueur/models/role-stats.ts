import { PlayerStatsQuery, StatsPeriod } from './player-stats';

/** Type de partie compté. */
export type MatchQueue = 'SoloDuo' | 'Flex' | 'Normal';

/** Type de partie choisi pour « Mes parties » ; `null` pour toutes. */
export type FiltreParties = MatchQueue | null;

/** Bilan d'un rôle (`GET /api/role-stats`) ; `games` à 0 : « 0 partie » et « -- % ». */
export interface RoleStatsRow {
  role: 'Top' | 'Jungle' | 'Mid' | 'Adc' | 'Support';
  roleLabel: string;
  games: number;
  wins: number;
  winRate: number;
}

/** Stats par rôle, de Top à Support. */
export interface RoleStats {
  queue: FiltreParties;
  period: StatsPeriod;
  roles: RoleStatsRow[];
}

/** Stats demandées ; la période est celle des statistiques. */
export interface RoleStatsQuery extends PlayerStatsQuery {
  queue: FiltreParties;
}
