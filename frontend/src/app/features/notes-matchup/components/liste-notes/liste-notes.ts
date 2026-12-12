import { ChangeDetectionStrategy, Component, inject, input, output, signal } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { Note } from '../../../../shared/ui/note/note';
import { MatchupNote } from '../../models/note';
import { CODE_CONFIRMATION, messageNote } from '../../services/messages-notes';
import { NotesApi } from '../../services/notes';
import { EditeurNote } from '../editeur-note/editeur-note';

/** Notes modifiables : chacune peut être corrigée, ou supprimée après confirmation. */
@Component({
  selector: 'app-liste-notes',
  imports: [EditeurNote, Note],
  templateUrl: './liste-notes.html',
  styleUrl: './liste-notes.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ListeNotes {
  private readonly api = inject(NotesApi);

  /** Les notes, dans l'ordre d'affichage. */
  readonly notes = input.required<MatchupNote[]>();
  /** Une note a été modifiée ou supprimée : la liste est à relire. */
  readonly change = output<void>();

  protected readonly enModification = signal<number | null>(null);
  protected readonly aConfirmer = signal<number | null>(null);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);

  protected modifier(id: number): void {
    this.erreur.set(null);
    this.aConfirmer.set(null);
    this.enModification.set(id);
  }

  protected enregistrer(id: number, texte: string): void {
    this.enCours.set(true);
    this.api.modifier(id, texte).subscribe({
      next: () => this.terminer(),
      error: (e) => this.echouer(e),
    });
  }

  /** Premier clic : l'API demande une confirmation. Second clic, confirmé : la note est supprimée. */
  protected supprimer(id: number, confirme: boolean): void {
    this.erreur.set(null);
    this.enModification.set(null);
    this.enCours.set(true);
    this.api.supprimer(id, confirme).subscribe({
      next: () => this.terminer(),
      error: (e) => {
        if (lireProblemDetails(e).code === CODE_CONFIRMATION) {
          this.enCours.set(false);
          this.aConfirmer.set(id);
        } else {
          this.echouer(e);
        }
      },
    });
  }

  private terminer(): void {
    this.enCours.set(false);
    this.enModification.set(null);
    this.aConfirmer.set(null);
    this.erreur.set(null);
    this.change.emit();
  }

  private echouer(erreur: unknown): void {
    this.enCours.set(false);
    this.erreur.set(messageNote(lireProblemDetails(erreur)));
  }
}
