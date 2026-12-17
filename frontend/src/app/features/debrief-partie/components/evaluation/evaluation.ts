import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { CleCritere, DebriefCriterion, DebriefRatings } from '../../models/debrief';
import { BarreNote } from '../barre-note/barre-note';

/** Changement de note sur un critère. */
export interface ChangementNote {
  cle: CleCritere;
  valeur: number | null;
}

/** Les critères de l'évaluation, par groupe, chacun avec ses barres. */
@Component({
  selector: 'app-evaluation',
  imports: [BarreNote],
  templateUrl: './evaluation.html',
  styleUrl: './evaluation.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Evaluation {
  readonly criteres = input.required<DebriefCriterion[]>();
  readonly notes = input.required<DebriefRatings>();
  readonly changer = output<ChangementNote>();

  /** Critères rangés par groupe, dans l'ordre reçu. */
  protected readonly groupes = computed(() => {
    const groupes: { nom: string; criteres: DebriefCriterion[] }[] = [];
    for (const critere of this.criteres()) {
      const dernier = groupes.at(-1);
      if (dernier?.nom === critere.group) {
        dernier.criteres.push(critere);
      } else {
        groupes.push({ nom: critere.group, criteres: [critere] });
      }
    }
    return groupes;
  });
}
