import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { LiveMatchup, LiveNote } from '../../../../core/partie/live-game';
import { Note, NoteAffichee } from '../../../../shared/ui/note/note';

/** Notes montrées d'un coup. */
const PAR_PAGE = 5;

/** Notes et débriefs du matchup pendant la partie, en lecture seule : les 5 plus récentes, puis 5 de plus à la demande. */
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
  /** Notes les plus récentes, données avec la partie : affichées en attendant la liste complète. */
  readonly recentes = input.required<LiveNote[]>();
  /** Nombre total de notes sur ce matchup. */
  readonly total = input.required<number>();

  private readonly cle = computed(() => `${this.matchup().champion.id}/${this.matchup().opponent.id}/${this.matchup().role}`);
  /** Toutes les notes, avec le score et le plaisir de jeu ; oubliées quand le matchup change. */
  protected readonly toutes = signal<NoteAffichee[] | null>(null);
  protected readonly nombreAffiche = signal(PAR_PAGE);
  protected readonly affichees = computed(() => (this.toutes() ?? this.recentes()).slice(0, this.nombreAffiche()));

  constructor() {
    effect(() => {
      this.cle();
      untracked(() => this.charger());
    });
  }

  protected voirPlus(): void {
    this.nombreAffiche.update((n) => n + PAR_PAGE);
  }

  private charger(): void {
    this.toutes.set(null);
    this.nombreAffiche.set(PAR_PAGE);
    const { champion, opponent, role } = this.matchup();
    const cle = this.cle();
    this.http.get<NoteAffichee[]>('/api/matchup-notes', { params: { championId: champion.id, opponentId: opponent.id, role } }).subscribe({
      next: (notes) => {
        if (cle === this.cle()) {
          this.toutes.set(notes);
        }
      },
      // Les notes récentes données avec la partie restent affichées.
      error: () => undefined,
    });
  }
}
