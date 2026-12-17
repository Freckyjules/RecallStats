import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** Note prête à afficher. */
export interface NoteAffichee {
  /** « 11/12/2026 · Défaite » */
  heading: string;
  /** Résultat de la partie notée ; `null` pour une note libre. */
  win: boolean | null;
  text: string;
  /** Score de la partie notée, « 7 / 3 / 9 » ; absent pour une note libre. */
  score?: string | null;
  /** Plaisir de jeu noté au débrief de la partie, de 0 à 5. */
  enjoyment?: number | null;
}

/** Note en lecture seule : pastille de couleur, entête, texte. Les actions éventuelles se placent à l'intérieur. */
@Component({
  selector: 'app-note',
  templateUrl: './note.html',
  styleUrl: './note.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Note {
  /** La note. */
  readonly note = input.required<NoteAffichee>();

  protected readonly segments = [1, 2, 3, 4, 5];
}
