import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** Note de 0 à 5 en barres : une case « 0 », cinq segments, la valeur et « × » pour l'effacer ; vide, elle affiche « Non noté ». */
@Component({
  selector: 'app-barre-note',
  templateUrl: './barre-note.html',
  styleUrl: './barre-note.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BarreNote {
  /** Nom du critère, lu par les lecteurs d'écran. */
  readonly libelle = input.required<string>();
  /** Note choisie ; `null` si le critère n'est pas noté. */
  readonly valeur = input<number | null>(null);
  /** Note proposée d'après la partie : barres plus claires, tant que le joueur n'y a pas touché. */
  readonly suggeree = input(false);
  /** Couleur du ressenti, pour le distinguer des notes de performance. */
  readonly ressenti = input(false);
  /** Le joueur choisit une note, ou l'efface (`null`). */
  readonly changer = output<number | null>();

  protected readonly segments = [1, 2, 3, 4, 5];
}
