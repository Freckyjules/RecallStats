import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { BandeauMatchup } from '../../../shared/ui/bandeau-matchup/bandeau-matchup';
import { HistoriqueMatchup } from '../../../shared/ui/historique-matchup/historique-matchup';
import { ObjetsMatchup } from '../../../shared/ui/objets-matchup/objets-matchup';
import { ObjetsMeilleursJoueurs } from '../../objets/objets-meilleurs-joueurs';
import { MatchupDesParties } from '../../parties/partie-matchup';
import { PartiesDuMatchup } from '../../parties/parties-du-matchup/parties-du-matchup';
import { LiveMatchup } from '../../partie/live-game';
import { SynchroParties } from '../../synchro/synchro-parties';

/**
 * Fiche d'un matchup, la même hors partie et pendant la partie : bandeau du bilan, objets à gauche, colonne de droite
 * remplie par la page (historique et notes), puis mes parties du matchup en bas.
 */
@Component({
  selector: 'app-fiche-matchup',
  imports: [BandeauMatchup, HistoriqueMatchup, ObjetsMatchup, PartiesDuMatchup],
  templateUrl: './fiche-matchup.html',
  styleUrl: './fiche-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FicheMatchup {
  protected readonly synchro = inject(SynchroParties);
  protected readonly meilleurs = inject(ObjetsMeilleursJoueurs);

  readonly matchup = input.required<LiveMatchup>();
  /** Ligne au-dessus du titre du bandeau. */
  readonly surtitre = input('Matchup');

  /** Matchup de mes parties ; il ne change que si le matchup change, même quand la partie est relue. */
  protected readonly parties = computed<MatchupDesParties>(
    () => ({ championId: this.matchup().champion.id, opponentId: this.matchup().opponent.id, role: this.matchup().role }),
    { equal: (a, b) => a.championId === b.championId && a.opponentId === b.opponentId && a.role === b.role },
  );
}
