import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { PreviousDebrief } from '../../models/debrief';

/** Débriefs déjà faits sur le matchup, du plus récent au plus ancien : date, résultat, score, point clé et plaisir de jeu. */
@Component({
  selector: 'app-debriefs-precedents',
  templateUrl: './debriefs-precedents.html',
  styleUrl: './debriefs-precedents.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DebriefsPrecedents {
  readonly debriefs = input.required<PreviousDebrief[]>();

  protected readonly segments = [1, 2, 3, 4, 5];

  /** « 12/12 » : le jour et le mois de la partie, à l'heure du joueur. */
  protected jour(date: string): string {
    return new Date(date).toLocaleDateString('fr-FR', { day: '2-digit', month: '2-digit' });
  }
}
