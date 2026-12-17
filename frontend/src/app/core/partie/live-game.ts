/** Champion affiché : identifiant Riot, nom français, portrait. */
export interface Champion {
  id: string;
  name: string;
  imageUrl: string;
}

/** Rôle joué. */
export type LaneRole = 'Top' | 'Jungle' | 'Mid' | 'Adc' | 'Support';

/** Historique des débriefs d'un matchup : nombre, résultats et moyenne de chaque critère. */
export interface MatchupHistory {
  count: number;
  wins: number;
  losses: number;
  averages: { key: string; label: string; average: number | null }[];
}

/** Matchup dans un rôle, avec l'historique du compte suivi. */
export interface LiveMatchup {
  champion: Champion;
  opponent: Champion;
  role: LaneRole;
  roleLabel: string;
  games: number;
  wins: number;
  winRate: number;
  /** Score moyen sur les parties dont Riot a donné le détail ; `null` sans détail. */
  averageKills?: number | null;
  averageDeaths?: number | null;
  averageAssists?: number | null;
  /** Écart moyen de CS avec l'adversaire à 15 min, sur les parties déjà relues ; `null` sans aucune. */
  averageCreepScoreGapAt15?: number | null;
  /** Historique des débriefs du matchup ; absent si l'API est plus ancienne que l'application. */
  history?: MatchupHistory;
  /** Absent si l'API est plus ancienne que l'application. */
  items?: MatchupItems;
}

/** Objet du jeu : nom français et icône. */
export interface Item {
  id: number;
  name: string;
  imageUrl: string;
}

/** Fréquence et résultat, calculés sur les parties qui ont atteint cette place du build. */
export interface ItemStats {
  games: number;
  pickRate: number;
  winRate: number;
  /** Assez de parties pour se fier au pourcentage de victoires. */
  isReliable: boolean;
}

/** Enchaînement des trois premiers objets. */
export interface ItemBuild extends ItemStats {
  items: Item[];
}

/** Objet joué à une place du build. */
export interface ItemPick extends ItemStats {
  item: Item;
}

/** Objets les plus joués sur un matchup : trois au plus à chaque place. */
export interface MatchupItems {
  /** Parties du matchup dont les objets sont connus. */
  games: number;
  /** Premier achat de la partie, hors potions et balises ; absent si l'API est plus ancienne que l'application. */
  starters?: ItemPick[];
  builds: ItemBuild[];
  fourth: ItemPick[];
  fifth: ItemPick[];
  boots: ItemPick[];
}

/** Note affichée pendant la partie : sans identifiant, elle est en lecture seule. */
export interface LiveNote {
  heading: string;
  win: boolean | null;
  text: string;
}

/** Situation du compte suivi dans le jeu. */
export type LiveGameStatus = 'Waiting' | 'InGame' | 'UnsupportedMode' | 'OtherAccount';

/** Partie terminée, telle que publiée par Riot. */
export interface FinishedGame {
  matchId: string;
  date: string;
  queueLabel: string;
  champion: Champion;
  opponent: Champion;
  role: LaneRole;
  roleLabel: string;
  win: boolean;
}

/** Partie qui vient de se terminer, sur laquelle écrire une note. */
export interface NotePrompt {
  champion: Champion;
  gameStartedAt: string;
  /** Absente pendant la minute environ que Riot met à publier la partie. */
  game: FinishedGame | null;
}

/** Partie en cours (`GET /api/live-game`, `POST /api/live-game/observation`). */
export interface LiveGame {
  status: LiveGameStatus;
  champion: Champion | null;
  /** Absent tant que l'adversaire ou mon rôle est inconnu. */
  matchup: LiveMatchup | null;
  /** Champions ennemis, parmi lesquels choisir ou corriger son adversaire. */
  enemies: Champion[];
  /** Le jeu ne donne pas mon rôle : il se choisit avec l'adversaire. */
  needsRole: boolean;
  /** Les trois notes les plus récentes du matchup. */
  recentNotes: LiveNote[];
  notesCount: number;
  otherRiotId: string | null;
  notePrompt: NotePrompt | null;
}
