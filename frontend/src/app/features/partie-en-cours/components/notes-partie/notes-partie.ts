import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { LiveMatchup, LiveNote } from '../../../../core/partie/live-game';
import { Note } from '../../../../shared/ui/note/note';

/** Notes du matchup pendant la partie, en lecture seule : les plus récentes d'abord, toutes à la demande. */
@Component({
  selector: 'app-notes-partie',
  imports: [Note],
  templateUrl: './notes-partie.html',
  styleUrl: './notes-partie.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotesPartie {
  private readonly http = inject(HttpClient);

  /** Matchup en cours. */
  readonly matchup = input.required<LiveMatchup>();
  /** Notes les plus récentes, données avec la partie. */
  readonly recentes = input.required<LiveNote[]>();
  /** Nombre total de notes sur ce matchup. */
  readonly total = input.required<number>();

  private readonly cle = computed(() => `${this.matchup().champion.id}/${this.matchup().opponent.id}/${this.matchup().role}`);
  /** Toutes les notes, une fois demandées ; oubliées quand le matchup change. */
  protected readonly toutes = signal<LiveNote[] | null>(null);
  protected readonly affichees = computed(() => this.toutes() ?? this.recentes());

  constructor() {
    effect(() => {
      this.cle();
      untracked(() => this.toutes.set(null));
    });
  }

  protected voirToutes(): void {
    const { champion, opponent, role } = this.matchup();
    const cle = this.cle();
    this.http.get<LiveNote[]>('/api/matchup-notes', { params: { championId: champion.id, opponentId: opponent.id, role } }).subscribe({
      next: (notes) => {
        if (cle === this.cle()) {
          this.toutes.set(notes);
        }
      },
      // Les notes récentes restent affichées, et le bouton permet de réessayer.
      error: () => undefined,
    });
  }
}
