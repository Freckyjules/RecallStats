import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { formaterPourcentage } from '../../format/format';
import { Portrait } from '../portrait/portrait';

/** Champion d'un matchup, tel qu'affiché. */
export interface ChampionAffiche {
  name: string;
  imageUrl: string;
}

/** Matchup dans un rôle, avec l'historique du compte suivi. */
export interface MatchupAffiche {
  champion: ChampionAffiche;
  opponent: ChampionAffiche;
  roleLabel: string;
  games: number;
  winRate: number;
}

/** « Mon historique : 5 parties, 60,0 % », ou « Premier matchup contre Zed ». */
export function texteHistorique(matchup: MatchupAffiche): string {
  if (matchup.games === 0) {
    return `Premier matchup contre ${matchup.opponent.name}`;
  }
  return `Mon historique : ${matchup.games} ${matchup.games > 1 ? 'parties' : 'partie'}, ${formaterPourcentage(matchup.winRate)}`;
}

/** Deux portraits séparés par « VS », le nom du matchup, le rôle et l'historique. */
@Component({
  selector: 'app-matchup',
  imports: [Portrait],
  templateUrl: './matchup.html',
  styleUrl: './matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Matchup {
  /** Le matchup à afficher. */
  readonly matchup = input.required<MatchupAffiche>();

  protected readonly historique = computed(() => texteHistorique(this.matchup()));
}
