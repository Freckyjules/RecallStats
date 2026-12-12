import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { formaterPourcentage } from '../../../../shared/format/format';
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
  protected readonly initiale = computed(() => this.file().rankLabel.charAt(0));
}
