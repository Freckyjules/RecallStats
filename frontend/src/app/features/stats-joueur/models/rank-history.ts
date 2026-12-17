import { StatsPeriod } from './player-stats';

/** File tracée. */
export type RankedQueue = 'SoloDuo' | 'Flex';

/** Granularité de la courbe. */
export type RankHistoryView = 'PerGame' | 'PerDay';

/** Point de la courbe (`GET /api/rank-history`). */
export interface RankPoint {
  recordedAt: string;
  date: string;
  rankLabel: string;
  leaguePoints: number;
  score: number;
  leaguePointsChange: number | null;
  win: boolean | null;
  championName: string | null;
  /** Faux pour un jour sans partie, en affichage par jour : le point reprend le rang de la veille. */
  played: boolean;
}

/** Repère de l'axe vertical : une division ou un palier. */
export interface RankAxisMark {
  label: string;
  score: number;
}

/** Évolution du rang dans une file. */
export interface RankHistory {
  queue: RankedQueue;
  view: RankHistoryView;
  period: StatsPeriod;
  historyStart: string | null;
  points: RankPoint[];
  axis: RankAxisMark[];
}

/** Courbe demandée ; la période est celle des statistiques. */
export interface RankHistoryQuery {
  queue: RankedQueue;
  view: RankHistoryView;
  period: StatsPeriod;
  from?: string;
  to?: string;
}
