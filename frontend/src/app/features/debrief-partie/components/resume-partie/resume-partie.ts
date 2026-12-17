import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { ilYA } from '../../../../shared/format/format';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { DebriefGame } from '../../models/debrief';

/** Bandeau du débrief : les deux champions, le résultat, puis le score, les CS, la durée et les LP. */
@Component({
  selector: 'app-resume-partie',
  imports: [Portrait],
  templateUrl: './resume-partie.html',
  styleUrl: './resume-partie.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResumePartie {
  readonly partie = input.required<DebriefGame>();

  protected readonly anciennete = computed(() => ilYA(new Date(this.partie().gameEndAt), new Date()));
  protected readonly score = computed(() => {
    const { kills, deaths, assists } = this.partie();
    return kills === null || deaths === null || assists === null ? '--' : `${kills} / ${deaths} / ${assists}`;
  });
  /** Écart de CS face à l'adversaire, s'il est connu. */
  protected readonly ecartCs = computed(() => {
    const { creepScore, opponentCreepScore } = this.partie();
    return creepScore === null || opponentCreepScore === null ? null : creepScore - opponentCreepScore;
  });
  protected readonly duree = computed(() => {
    const secondes = this.partie().durationSeconds;
    return secondes === null ? '--' : `${Math.floor(secondes / 60)} min`;
  });

  protected signe(valeur: number): string {
    return valeur > 0 ? `+${valeur}` : valeur < 0 ? `−${Math.abs(valeur)}` : '0';
  }
}
