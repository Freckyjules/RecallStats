import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, Subscription, from, switchMap } from 'rxjs';
import { SynchroParties } from '../synchro/synchro-parties';
import { JeuLocal } from './jeu-local';
import { LiveGame } from './live-game';

/** Délai entre deux regards sur le jeu : le jeu est lu sur ce PC, rien n'est demandé à Riot. */
export const DELAI_REGARD_MS = 5_000;
/** Riot met environ une minute à publier une partie terminée : on la redemande à ce rythme, un nombre limité de fois. */
export const DELAI_PUBLICATION_MS = 50_000;
const ESSAIS_PUBLICATION = 10;

/** Regarde si une partie est en cours et bascule d'écran à son début et à sa fin. */
@Injectable({ providedIn: 'root' })
export class SuiviPartie {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly synchro = inject(SynchroParties);
  private readonly jeu = inject(JeuLocal);
  private regard: Subscription | undefined;
  private minuterie: ReturnType<typeof setTimeout> | undefined;
  private publication: ReturnType<typeof setTimeout> | undefined;
  /** Dernier débrief ouvert de lui-même : il ne s'ouvre qu'une fois, même si le joueur va ailleurs. */
  private debriefOuvert: string | null = null;

  /** Dernière situation connue ; `null` tant que le jeu n'a pas été regardé. */
  readonly partie = signal<LiveGame | null>(null);
  /** Augmente à chaque note écrite ou proposition écartée, pour relire les listes de notes. */
  readonly notesEcrites = signal(0);

  /** Une partie est ouverte dans le jeu, prise en charge ou non. */
  readonly enJeu = computed(() => (this.partie()?.status ?? 'Waiting') !== 'Waiting');
  /** Partie terminée et publiée par Riot dont le débrief attend ; `null` s'il n'y en a pas. */
  readonly debriefEnAttente = computed(() => this.partie()?.notePrompt?.game?.matchId ?? null);

  /** Regarde tout de suite, puis toutes les quelques secondes. */
  demarrer(): void {
    clearTimeout(this.minuterie);
    this.regard?.unsubscribe();
    this.regard = this.regarder().subscribe({
      next: (partie) => {
        this.appliquer(partie);
        this.programmer();
      },
      // Aucun compte suivi, ou API arrêtée : l'écran du compte le dit déjà.
      error: () => this.programmer(),
    });
  }

  /** Le compte affiché a changé : la partie de l'ancien est oubliée, celle du nouveau est demandée. */
  relancer(): void {
    this.arreter();
    this.partie.set(null);
    this.demarrer();
  }

  /** Arrête de regarder. */
  arreter(): void {
    this.regard?.unsubscribe();
    clearTimeout(this.minuterie);
    clearTimeout(this.publication);
  }

  /** Remplace la situation par celle renvoyée après une action du joueur. */
  remplacer(partie: LiveGame): void {
    this.partie.set(partie);
  }

  /** La note proposée est enregistrée : l'API a déjà clos la proposition. */
  noteEcrite(): void {
    this.partie.update((p) => (p ? { ...p, notePrompt: null } : p));
    this.notesEcrites.update((n) => n + 1);
  }

  /** Écarte la proposition de note. */
  ignorerNote(): void {
    this.partie.update((p) => (p ? { ...p, notePrompt: null } : p));
    this.http.delete<void>('/api/live-game/note-prompt').subscribe({ error: () => undefined });
  }

  /** L'application PC envoie la partie qu'elle lit ; sans partie, ou dans un navigateur, la situation connue suffit. */
  private regarder(): Observable<LiveGame> {
    const situation = this.http.get<LiveGame>('/api/live-game');
    if (!this.jeu.disponible) {
      return situation;
    }
    return from(this.jeu.lire()).pipe(switchMap((partie) => (partie ? this.http.post<LiveGame>('/api/live-game/observation', partie) : situation)));
  }

  private appliquer(partie: LiveGame): void {
    const etaitEnJeu = this.enJeu();
    this.partie.set(partie);
    if (!etaitEnJeu && this.enJeu()) {
      void this.router.navigateByUrl('/partie-en-cours');
    } else if (etaitEnJeu && !this.enJeu()) {
      void this.router.navigateByUrl('/');
      this.attendrePublication(ESSAIS_PUBLICATION);
    }

    // Dès que Riot publie la partie terminée, son débrief s'ouvre.
    const debrief = this.debriefEnAttente();
    if (debrief && debrief !== this.debriefOuvert) {
      this.debriefOuvert = debrief;
      void this.router.navigate(['/debrief', debrief]);
    }
  }

  private attendrePublication(essais: number): void {
    clearTimeout(this.publication);
    this.publication = setTimeout(() => {
      const note = this.partie()?.notePrompt;
      if (essais > 0 && (essais === ESSAIS_PUBLICATION || (note && !note.game))) {
        this.synchro.demarrer();
        this.attendrePublication(essais - 1);
      }
    }, DELAI_PUBLICATION_MS);
  }

  private programmer(): void {
    clearTimeout(this.minuterie);
    this.minuterie = setTimeout(() => this.demarrer(), DELAI_REGARD_MS);
  }
}
