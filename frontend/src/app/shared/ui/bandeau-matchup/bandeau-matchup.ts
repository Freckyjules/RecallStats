import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { Portrait } from '../portrait/portrait';

/** Matchup et bilan de mes parties, tels qu'affichés. */
export interface BilanMatchup {
  champion: { name: string; imageUrl: string };
  opponent: { name: string; imageUrl: string };
  roleLabel: string;
  games: number;
  wins: number;
  winRate: number;
  averageKills?: number | null;
  averageDeaths?: number | null;
  averageAssists?: number | null;
  averageCreepScoreGapAt15?: number | null;
}

const UNE_DECIMALE = new Intl.NumberFormat('fr-FR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });

/** Bandeau d'un matchup : les deux champions, puis le bilan de mes parties contre ce champion. */
@Component({
  selector: 'app-bandeau-matchup',
  imports: [Portrait],
  templateUrl: './bandeau-matchup.html',
  styleUrl: './bandeau-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BandeauMatchup {
  readonly matchup = input.required<BilanMatchup>();
  /** Ligne au-dessus du titre, ex. « Partie en cours ». */
  readonly surtitre = input('Matchup');

  protected readonly parties = computed(() => {
    const n = this.matchup().games;
    return `${n} partie${n > 1 ? 's' : ''}`;
  });
  protected readonly taux = computed(() => `${Math.round(this.matchup().winRate)} %`);
  /** Orange de 49 à 51 %, vert au-dessus, rouge en dessous. */
  protected readonly couleurTaux = computed(() => {
    const taux = this.matchup().winRate;
    return taux > 51 ? 'victoire' : taux < 49 ? 'defaite' : 'egalite';
  });
  protected readonly score = computed(() => {
    const { averageKills, averageDeaths, averageAssists } = this.matchup();
    return averageKills == null || averageDeaths == null || averageAssists == null
      ? '--'
      : [averageKills, averageDeaths, averageAssists].map((v) => UNE_DECIMALE.format(v)).join(' / ');
  });
  protected readonly ecart = computed(() => {
    const ecart = this.matchup().averageCreepScoreGapAt15;
    if (ecart == null) {
      return null;
    }
    const arrondi = Math.round(ecart);
    return { texte: arrondi > 0 ? `+${arrondi}` : arrondi < 0 ? `−${Math.abs(arrondi)}` : '0', signe: Math.sign(arrondi) };
  });
}
