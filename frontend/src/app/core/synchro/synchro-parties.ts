import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Subscription } from 'rxjs';

/** Avancement de la lecture des parties de la saison (`POST /api/match-sync`). */
export interface MatchSync {
  total: number;
  pending: number;
  /** Parties dont les objets sont utiles ; absent si l'API est plus ancienne que l'application. */
  itemsTotal?: number;
  itemsPending?: number;
}

/** Délai entre deux paquets tant qu'il reste des parties à lire : sous la limite d'appels de Riot (ADR 0008). */
export const DELAI_PAQUET_MS = 20_000;
/** Délai entre deux vérifications quand tout est lu, ou quand Riot ne répond pas. */
export const DELAI_VEILLE_MS = 2 * 60_000;

/** Lit les parties de la saison en tâche de fond, tant que l'application est ouverte. */
@Injectable({ providedIn: 'root' })
export class SynchroParties {
  private readonly http = inject(HttpClient);
  private minuterie: ReturnType<typeof setTimeout> | undefined;
  private lecture: Subscription | undefined;

  /** Dernier avancement connu. */
  readonly avancement = signal<MatchSync | null>(null);
  /** Augmente à chaque paquet lu : les écrans qui comptent les parties se rechargent. */
  readonly version = signal(0);

  /** « Lecture des parties de la saison : 320 / 781 », vide quand tout est lu. */
  readonly texte = computed(() => {
    const a = this.avancement();
    return a && a.pending > 0 ? `Lecture des parties de la saison : ${a.total - a.pending} / ${a.total}` : '';
  });

  /** « Lecture des objets : 120 / 640 », vide quand tout est lu. */
  readonly texteObjets = computed(() => {
    const { itemsTotal = 0, itemsPending = 0 } = this.avancement() ?? {};
    return itemsPending > 0 ? `Lecture des objets : ${itemsTotal - itemsPending} / ${itemsTotal}` : '';
  });

  /** Lit un paquet tout de suite, puis continue en tâche de fond. */
  demarrer(): void {
    clearTimeout(this.minuterie);
    const restaient = this.avancement()?.pending ?? -1;
    const total = this.avancement()?.total ?? -1;
    const objetsRestaient = this.avancement()?.itemsPending ?? 0;
    this.lecture = this.http.post<MatchSync>('/api/match-sync', null).subscribe({
      next: (avancement) => {
        this.avancement.set(avancement);
        const objetsRestent = avancement.itemsPending ?? 0;
        if (avancement.pending !== restaient || avancement.total !== total || objetsRestent !== objetsRestaient) {
          this.version.update((v) => v + 1);
        }
        this.programmer(avancement.pending + objetsRestent > 0 ? DELAI_PAQUET_MS : DELAI_VEILLE_MS);
      },
      // Aucun compte suivi, ou Riot indisponible : les écrans le disent déjà, on réessaie plus tard.
      error: () => this.programmer(DELAI_VEILLE_MS),
    });
  }

  /** Le compte suivi a changé : on oublie l'avancement de l'ancien, et les écrans se rechargent. */
  relancer(): void {
    this.lecture?.unsubscribe();
    this.avancement.set(null);
    this.demarrer();
  }

  /** Arrête la lecture. */
  arreter(): void {
    clearTimeout(this.minuterie);
  }

  private programmer(delai: number): void {
    clearTimeout(this.minuterie);
    this.minuterie = setTimeout(() => this.demarrer(), delai);
  }
}
