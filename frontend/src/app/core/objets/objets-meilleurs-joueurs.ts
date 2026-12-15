import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Subscription } from 'rxjs';
import { LaneRole, MatchupItems } from '../partie/live-game';

/** Matchup dont on cherche les objets. */
export interface MatchupCherche {
  championId: string;
  opponentId: string;
  role: LaneRole;
}

/** Joueurs dont l'écran montre les objets : le joueur lui-même, les spécialistes du champion, ou tous les Master et plus. */
export type SourceObjets = 'mes-objets' | 'specialistes' | 'master';

/** Objets des meilleurs joueurs et avancement de la recherche (`POST /api/top-player-items/search`). */
export interface TopPlayerItems {
  items: MatchupItems;
  /** Des parties restent peut-être à trouver. */
  isSearching: boolean;
  /** Riot ne répond plus : la recherche reprendra d'elle-même. */
  isPaused: boolean;
  playersTotal: number;
  /** Joueurs dont on ne connaît pas encore les champions préférés. */
  playersPending: number;
  /** Part des joueurs Master et plus déjà lus, en %, pour « Master + » ; absent ou `null` une fois tout lu. */
  masterProgress?: number | null;
}

/** Délai entre deux nouvelles tant que la recherche avance. */
export const DELAI_RECHERCHE_MS = 4_000;
/** Délai entre deux nouvelles quand tout est trouvé, ou quand l'API ne répond pas. */
export const DELAI_REPOS_MS = 60_000;

const CLE = 'recallstats.objets';
// Valeur gardée par les versions qui n'avaient que « Mes objets » et « Meilleurs joueurs ».
const ANCIENS_SPECIALISTES = 'meilleurs-joueurs';
const SOURCES: SourceObjets[] = ['mes-objets', 'specialistes', 'master'];
const AUCUN: MatchupItems = { games: 0, builds: [], fourth: [], fifth: [], boots: [] };

/** Objets des meilleurs joueurs sur le matchup affiché, et choix « Mes objets / Spécialistes / Master + » retenu par cet appareil. */
@Injectable({ providedIn: 'root' })
export class ObjetsMeilleursJoueurs {
  private readonly http = inject(HttpClient);
  private minuterie: ReturnType<typeof setTimeout> | undefined;
  private demande: Subscription | undefined;
  private matchup: MatchupCherche | null = null;

  private readonly choisi = signal<SourceObjets>(lireStockage());
  private readonly resultat = signal<TopPlayerItems | null>(null);
  private readonly injoignable = signal(false);

  /** Le choix retenu par cet appareil. */
  readonly source = this.choisi.asReadonly();

  /** Ce que l'écran montre ; `null` quand le joueur a choisi ses propres objets. */
  readonly affiche = computed(() => {
    if (this.choisi() === 'mes-objets') {
      return null;
    }

    const resultat = this.resultat();
    const master = this.choisi() === 'master';
    const progression = master ? (resultat?.masterProgress ?? null) : null;
    return {
      objets: resultat?.items ?? AUCUN,
      compteur: this.injoignable() ? 'Les objets des meilleurs joueurs sont indisponibles pour le moment' : compteur(resultat),
      avancement: master ? lecture(progression) : recensement(resultat),
      progression,
    };
  });

  /** Choisit les objets à montrer, d'un lancement à l'autre. */
  choisir(source: SourceObjets): void {
    if (source === this.choisi()) {
      return;
    }

    this.choisi.set(source);
    this.resultat.set(null);
    this.injoignable.set(false);
    try {
      localStorage.setItem(CLE, source);
    } catch {
      // Stockage refusé par le navigateur : le choix vaut jusqu'à la fermeture.
    }
    this.relancer();
  }

  /** Suit le matchup affiché ; sans effet s'il n'a pas changé. */
  suivre(matchup: MatchupCherche | null): void {
    const inchange =
      matchup?.championId === this.matchup?.championId && matchup?.opponentId === this.matchup?.opponentId && matchup?.role === this.matchup?.role;
    if (inchange) {
      return;
    }

    this.matchup = matchup;
    this.resultat.set(null);
    this.injoignable.set(false);
    this.relancer();
  }

  private relancer(): void {
    clearTimeout(this.minuterie);
    this.demande?.unsubscribe();
    if (this.choisi() === 'mes-objets' || !this.matchup) {
      return;
    }

    const params = { source: this.choisi() === 'master' ? 'Master' : 'Specialists' };
    this.demande = this.http.post<TopPlayerItems>('/api/top-player-items/search', this.matchup, { params }).subscribe({
      next: (resultat) => {
        this.resultat.set(resultat);
        this.injoignable.set(false);
        this.programmer(resultat.isSearching ? DELAI_RECHERCHE_MS : DELAI_REPOS_MS);
      },
      // Les objets déjà reçus restent affichés : on ne prévient que s'il n'y en a pas.
      error: () => {
        this.injoignable.set(this.resultat() === null);
        this.programmer(DELAI_REPOS_MS);
      },
    });
  }

  private programmer(delai: number): void {
    this.minuterie = setTimeout(() => this.relancer(), delai);
  }
}

function compteur(resultat: TopPlayerItems | null): string {
  if (resultat?.isPaused) {
    return 'Recherche en pause, le service Riot ne répond pas';
  }

  const parties = resultat?.items.games ?? 0;
  if (parties === 0) {
    return resultat && !resultat.isSearching ? '' : 'Recherche en cours';
  }

  const trouvees = parties > 1 ? `${parties} parties trouvées` : '1 partie trouvée';
  return resultat?.isSearching ? `${trouvees}, recherche en cours` : trouvees;
}

function recensement(resultat: TopPlayerItems | null): string {
  if (!resultat || resultat.playersPending === 0) {
    return '';
  }

  const nombre = (n: number) => n.toLocaleString('fr-FR');
  return `Recensement des spécialistes : ${nombre(resultat.playersTotal - resultat.playersPending)} / ${nombre(resultat.playersTotal)} joueurs`;
}

function lecture(progression: number | null): string {
  return progression === null ? '' : `Lecture des parties Master + : ${progression} %`;
}

function lireStockage(): SourceObjets {
  try {
    const valeur = localStorage.getItem(CLE);
    if (valeur === ANCIENS_SPECIALISTES) {
      return 'specialistes';
    }

    return SOURCES.find((source) => source === valeur) ?? 'mes-objets';
  } catch {
    return 'mes-objets';
  }
}
