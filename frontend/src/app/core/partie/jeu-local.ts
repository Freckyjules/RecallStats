import { Injectable } from '@angular/core';
import { LaneRole } from './live-game';

/** Joueur lu dans le jeu ; le Riot ID est vide pour les autres joueurs. */
export interface ObservedPlayer {
  riotId: string;
  championId: string;
  team: string;
  role: LaneRole | null;
}

/** Partie lue dans le jeu par l'application PC (`POST /api/live-game/observation`). */
export interface ObservedGame {
  gameMode: string;
  gameTimeSeconds: number;
  activeRiotId: string | null;
  players: ObservedPlayer[];
}

/** Résultat d'une recherche de mise à jour par l'application PC. */
export type UpdateCheck =
  | { status: 'up-to-date'; version: string }
  | { status: 'downloading'; version: string }
  | { status: 'ready'; version: string }
  | { status: 'failed' };

/** Affichage de la fenêtre de l'application PC. */
export type WindowMode = 'windowed' | 'maximized' | 'fullscreen';

/** Écran branché au PC, à sa place sur le bureau Windows. */
export interface PcScreen {
  id: number;
  label: string;
  bounds: { x: number; y: number; width: number; height: number };
  isPrimary: boolean;
}

/** Réglages de la fenêtre, et les écrans entre lesquels choisir. */
export interface WindowSettings {
  screens: PcScreen[];
  screenId: number;
  mode: WindowMode;
}

/** Rang daté lu sur LeagueOfGraphs par l'application PC. */
export interface ImportedRank {
  queue: 'SoloDuo' | 'Flex';
  tier: string;
  division: string;
  leaguePoints: number;
  recordedAt: string;
}

/** Lecture de l'historique : réussie, abandonnée (fenêtre fermée) ou profil introuvable. */
export type RankImportReading = { status: 'read'; points: ImportedRank[] } | { status: 'cancelled' } | { status: 'not-found' };

/** Pont ajouté à la page par l'application PC (`desktop/src/preload.ts`) ; absent dans un navigateur. */
export interface PontPc {
  readGame(): Promise<ObservedGame | null>;
  /** Ouvre la page du profil et lit son historique ; `null` si le joueur est mal formé. */
  readRankHistory(player: { riotId: string; region: string }): Promise<RankImportReading | null>;
  /** Cherche une mise à jour tout de suite. */
  checkUpdate(): Promise<UpdateCheck>;
  /** Attend la fin du téléchargement en cours. */
  finishUpdateDownload(): Promise<UpdateCheck>;
  /** Version téléchargée, prête à installer ; `null` s'il n'y en a pas, ou pendant une partie. */
  readyUpdate(): Promise<string | null>;
  installUpdate(): Promise<void>;
  readWindowSettings(): Promise<WindowSettings>;
  /** Enregistre le choix et place la fenêtre tout de suite. */
  saveWindowSettings(choice: { screenId: number; mode: WindowMode }): Promise<WindowSettings>;
}

declare global {
  interface Window {
    recallStats?: PontPc;
  }
}

/** Accès au jeu ouvert sur ce PC, possible seulement dans l'application PC. */
@Injectable({ providedIn: 'root' })
export class JeuLocal {
  private readonly pont = window.recallStats;

  /** La page est affichée par l'application PC, qui sait lire le jeu. */
  readonly disponible = this.pont !== undefined;

  /** Lit la partie ouverte dans le jeu ; `null` s'il n'y en a pas, ou si le jeu n'a pas pu être lu. */
  async lire(): Promise<ObservedGame | null> {
    try {
      return (await this.pont?.readGame()) ?? null;
    } catch {
      return null;
    }
  }
}
