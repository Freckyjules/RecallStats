import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** Note prête à afficher. */
export interface NoteAffichee {
  /** « 11/12/2026 · Défaite » */
  heading: string;
  /** Résultat de la partie notée ; `null` pour une note libre. */
  win: boolean | null;
  text: string;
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
}
