import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { formaterPourcentage } from '../../../../shared/format/format';
import { CADRE_EMBLEME, palierDuRang } from '../../models/paliers';
import { QueueStats } from '../../models/player-stats';

/** Carte d'une file classée : rang et LP du moment, bilan de la période. */
@Component({
  selector: 'app-carte-rang',
  templateUrl: './carte-rang.html',
  styleUrl: './carte-rang.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CarteRang {
  /** Statistiques de la file. */
  readonly file = input.required<QueueStats>();

  protected readonly pourcentage = computed(() => formaterPourcentage(this.file().winRate));
  /** Emblème du palier ; `null` pour « Non classé ». */
  protected readonly embleme = computed(() => palierDuRang(this.file().rankLabel)?.embleme ?? null);
  protected readonly cadreEmbleme = CADRE_EMBLEME;
}
