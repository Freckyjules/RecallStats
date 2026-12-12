import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TrackedAccount } from '../../models/tracked-account';

/** Liste des joueurs suivis ; n'appelle pas l'API, émet le joueur à afficher. */
@Component({
  selector: 'app-joueurs-suivis',
  templateUrl: './joueurs-suivis.html',
  styleUrl: './joueurs-suivis.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class JoueursSuivis {
  /** Tous les comptes déjà déclarés. */
  readonly joueurs = input.required<TrackedAccount[]>();
  /** Riot ID du compte affiché. */
  readonly actuel = input<string | null>(null);
  /** Changement en cours : bloque les boutons. */
  readonly enCours = input(false);

  /** Le joueur à afficher. */
  readonly choisir = output<TrackedAccount>();
}
