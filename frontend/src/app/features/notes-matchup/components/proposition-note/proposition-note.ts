import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { NotePrompt } from '../../../../core/partie/live-game';
import { Portrait } from '../../../../shared/ui/portrait/portrait';

/** Proposition d'écrire une note, affichée à la fin d'une partie. */
@Component({
  selector: 'app-proposition-note',
  imports: [Portrait],
  templateUrl: './proposition-note.html',
  styleUrl: './proposition-note.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PropositionNote {
  /** Partie qui vient de se terminer. */
  readonly partie = input.required<NotePrompt>();
  /** Le joueur ne veut pas écrire de note maintenant. */
  readonly ignorer = output<void>();
}
