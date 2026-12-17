import { Champion, LaneRole } from '../../../core/partie/live-game';

/** Notes de 0 à 5 d'un débrief, une par critère ; `null` pour un critère non noté. */
export interface DebriefRatings {
  earlyLane: number | null;
  preSix: number | null;
  postSix: number | null;
  waveManagement: number | null;
  allIn: number | null;
  teamfights: number | null;
  scaling: number | null;
  enjoyment: number | null;
}

/** Résumé de la partie en haut du débrief ; les chiffres manquent quand Riot n'a pas donné le détail. */
export interface DebriefGame {
  matchId: string;
  gameEndAt: string;
  queueLabel: string;
  champion: Champion;
  opponent: Champion;
  role: LaneRole;
  roleLabel: string;
  win: boolean;
  kills: number | null;
  deaths: number | null;
  assists: number | null;
  creepScore: number | null;
  opponentCreepScore: number | null;
  durationSeconds: number | null;
  leaguePointsChange: number | null;
}

/** Débrief déjà enregistré sur le matchup. */
export interface PreviousDebrief {
  matchId: string;
  gameEndAt: string;
  win: boolean;
  score: string | null;
  keyPoint: string | null;
  ratings: DebriefRatings;
}

/** Clé d'un critère, celle de ses notes. */
export type CleCritere = keyof DebriefRatings;

/** Critère de l'évaluation, dans l'ordre de l'écran. */
export interface DebriefCriterion {
  key: CleCritere;
  group: string;
  label: string;
  hint: string | null;
  /** Note proposée d'après le déroulé de la partie ; `null` sans proposition. */
  suggestion: number | null;
  /** Ce qui justifie la proposition, ou pourquoi il n'y en a pas. */
  reason: string | null;
}

/** Moyenne d'un critère sur les débriefs du matchup ; `null` s'il n'a jamais été noté. */
export interface DebriefAverage {
  key: CleCritere;
  label: string;
  average: number | null;
}

/** Historique du matchup : débriefs, résultats et moyennes. */
export interface DebriefHistory {
  count: number;
  wins: number;
  losses: number;
  averages: DebriefAverage[];
}

/** Débrief d'une partie (`GET /api/debriefs/{matchId}`). */
export interface Debrief {
  game: DebriefGame;
  isSaved: boolean;
  /** Notes enregistrées ; `null` tant que le débrief ne l'est pas. */
  savedRatings: DebriefRatings | null;
  criteria: DebriefCriterion[];
  history: DebriefHistory;
  previous: PreviousDebrief[];
}

/** Débrief à enregistrer (`POST /api/debriefs`). */
export interface SaveDebriefRequest {
  matchId: string;
  keyPoint: string | null;
  ratings: DebriefRatings;
}

/** Notes de départ : celles que propose la partie, les autres non notées. */
export function notesProposees(criteres: DebriefCriterion[]): DebriefRatings {
  const notes = notesVides();
  for (const critere of criteres) {
    notes[critere.key] = critere.suggestion;
  }
  return notes;
}

/** Aucun critère noté. */
export function notesVides(): DebriefRatings {
  return { earlyLane: null, preSix: null, postSix: null, waveManagement: null, allIn: null, teamfights: null, scaling: null, enjoyment: null };
}
