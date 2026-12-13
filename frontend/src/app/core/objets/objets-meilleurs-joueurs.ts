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
}

/** Délai entre deux nouvelles tant que la recherche avance. */
export const DELAI_RECHERCHE_MS = 4_000;
/** Délai entre deux nouvelles quand tout est trouvé, ou quand l'API ne répond pas. */
export const DELAI_REPOS_MS = 60_000;

const CLE = 'recallstats.objets';
const MEILLEURS = 'meilleurs-joueurs';
const AUCUN: MatchupItems = { games: 0, builds: [], fourth: [], fifth: [], boots: [] };

/** Objets des meilleurs joueurs sur le matchup affiché, et choix « Mes objets / Meilleurs joueurs » retenu par cet appareil. */
@Injectable({ providedIn: 'root' })
export class ObjetsMeilleursJoueurs {
  private readonly http = inject(HttpClient);
  private minuterie: ReturnType<typeof setTimeout> | undefined;
  private demande: Subscription | undefined;
  private matchup: MatchupCherche | null = null;

  private readonly choisi = signal(lireStockage());
  private readonly resultat = signal<TopPlayerItems | null>(null);
  private readonly injoignable = signal(false);

  /** Ce que l'écran montre ; `null` quand le joueur a choisi ses propres objets. */
  readonly affiche = computed(() => {
    if (!this.choisi()) {
      return null;
    }

    const resultat = this.resultat();
    return {
      objets: resultat?.items ?? AUCUN,
      compteur: this.injoignable() ? 'Les objets des meilleurs joueurs sont indisponibles pour le moment' : compteur(resultat),
      avancement: recensement(resultat),
    };
  });

  /** Choisit entre les objets des meilleurs joueurs et ceux du joueur, d'un lancement à l'autre. */
  choisir(meilleurs: boolean): void {
    this.choisi.set(meilleurs);
    try {
      localStorage.setItem(CLE, meilleurs ? MEILLEURS : 'mes-objets');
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
    if (!this.choisi() || !this.matchup) {
      return;
    }

    this.demande = this.http.post<TopPlayerItems>('/api/top-player-items/search', this.matchup).subscribe({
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

function lireStockage(): boolean {
  try {
    return localStorage.getItem(CLE) === MEILLEURS;
  } catch {
    return false;
  }
}
