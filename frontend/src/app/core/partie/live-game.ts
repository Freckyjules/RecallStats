/** Champion affiché : identifiant Riot, nom français, portrait. */
export interface Champion {
  id: string;
  name: string;
  imageUrl: string;
}

/** Situation du compte suivi dans le jeu. */
export type LiveGameStatus = 'Waiting' | 'InGame' | 'UnsupportedMode' | 'OtherAccount';

/** Partie qui vient de se terminer, sur laquelle écrire une note. */
export interface NotePrompt {
  champion: Champion;
  gameStartedAt: string;
}

/** Partie en cours (`GET /api/live-game`). */
export interface LiveGame {
  status: LiveGameStatus;
  champion: Champion | null;
  otherRiotId: string | null;
  notePrompt: NotePrompt | null;
}
