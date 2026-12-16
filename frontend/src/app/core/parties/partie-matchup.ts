import { LaneRole } from '../partie/live-game';

/** Image du jeu, avec son nom français. */
export interface IconeJeu {
  name: string;
  imageUrl: string;
}

/** Champion d'une partie. */
export interface ChampionJeu extends IconeJeu {
  id: string;
}

/** Chiffres et objets de l'adversaire de lane. */
export interface AdversairePartie {
  kills: number;
  deaths: number;
  assists: number;
  creepScore: number;
  items: IconeJeu[];
}

/** Détail d'une partie, réduit à ce que montre le face-à-face. */
export interface DetailFaceAFace {
  kills: number;
  deaths: number;
  assists: number;
  creepScore: number;
  durationSeconds: number;
  items: IconeJeu[];
  blueTeam: ChampionJeu[];
  redTeam: ChampionJeu[];
  /** `null` tant que Riot ne les a pas donnés. */
  opponent: AdversairePartie | null;
}

/** Une de mes parties du matchup. */
export interface PartieDuMatchup {
  matchId: string;
  gameEndAt: string;
  queueLabel: string;
  win: boolean;
  isRemake: boolean;
  champion: ChampionJeu;
  opponent: ChampionJeu | null;
  details: DetailFaceAFace | null;
}

/** Mes dernières parties d'un matchup (`GET /api/games?championId=…&opponentId=…&role=…`). */
export interface ListePartiesDuMatchup {
  games: PartieDuMatchup[];
  hasMore: boolean;
  hasMissingDetails: boolean;
}

/** Matchup dont on montre les parties. */
export interface MatchupDesParties {
  championId: string;
  opponentId: string;
  role: LaneRole;
}
