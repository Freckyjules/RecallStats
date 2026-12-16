import { PlayerStatsQuery, StatsPeriod } from './player-stats';
import { FiltreParties } from './role-stats';

/** Champion, avec son nom français et son portrait. */
export interface ChampionStatsChampion {
  id: string;
  name: string;
  imageUrl: string;
}

/** Bilan d'un champion (`GET /api/champion-stats`). */
export interface ChampionStatsRow {
  champion: ChampionStatsChampion;
  games: number;
  wins: number;
  losses: number;
  winRate: number;
}

/** Champions joués sur la période, du plus joué au moins joué. */
export interface ChampionStats {
  queue: FiltreParties;
  period: StatsPeriod;
  champions: ChampionStatsRow[];
}

/** Stats demandées ; la période est celle des statistiques. */
export interface ChampionStatsQuery extends PlayerStatsQuery {
  queue: FiltreParties;
}
