import { ChangeDetectionStrategy, Component, computed, inject, input, output, signal } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { NotePrompt } from '../../../../core/partie/live-game';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { RecentGame } from '../../models/note';
import { messageNote } from '../../services/messages-notes';
import { NotesApi } from '../../services/notes';
import { EditeurNote } from '../editeur-note/editeur-note';

/** Proposition d'écrire une note, affichée à la fin d'une partie. */
@Component({
  selector: 'app-proposition-note',
  imports: [EditeurNote, Portrait],
  templateUrl: './proposition-note.html',
  styleUrl: './proposition-note.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PropositionNote {
  private readonly api = inject(NotesApi);

  /** Partie qui vient de se terminer. */
  readonly partie = input.required<NotePrompt>();
  /** Le joueur ne veut pas écrire de note maintenant. */
  readonly ignorer = output<void>();
  /** La note est enregistrée. */
  readonly ecrite = output<void>();

  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);

  /** La partie publiée par Riot : sans elle, ni résultat ni adversaire certain. */
  protected readonly publiee = computed<RecentGame | null>(() => {
    const jeu = this.partie().game;
    return jeu ? { ...jeu, note: null } : null;
  });
  protected readonly attente = computed(() => (this.publiee() ? null : 'En attente du résultat publié par Riot, une minute environ…'));
  protected readonly titre = computed(() => {
    const jeu = this.publiee();
    return jeu ? `${jeu.champion.name} vs ${jeu.opponent.name} · ${jeu.win ? 'Victoire' : 'Défaite'}` : `Partie terminée avec ${this.partie().champion.name}`;
  });

  protected ecrire(texte: string): void {
    const jeu = this.publiee();
    if (!jeu) {
      return;
    }
    this.enCours.set(true);
    this.api.ecrire(jeu, texte).subscribe({
      next: () => {
        this.enCours.set(false);
        this.ecrite.emit();
      },
      error: (e) => {
        this.enCours.set(false);
        this.erreur.set(messageNote(lireProblemDetails(e)));
      },
    });
  }
}
