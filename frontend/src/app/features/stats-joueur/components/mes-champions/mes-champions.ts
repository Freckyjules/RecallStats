import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { formaterPourcentage } from '../../../../shared/format/format';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { ChampionStats } from '../../models/champion-stats';
import { PlayerStatsQuery } from '../../models/player-stats';
import { FiltreParties } from '../../models/role-stats';
import { messagePour } from '../../services/messages-erreur';
import { StatsChampionsApi } from '../../services/stats-champions';

/** Nombre de champions affichés d'emblée, puis ajoutés à chaque « Voir plus ». */
export const CHAMPIONS_PAR_PAGE = 5;

/** Carte « Mes champions » : parties, victoires / défaites et pourcentage de victoires, du plus joué au moins joué. */
@Component({
  selector: 'app-mes-champions',
  imports: [Filtres, Portrait],
  templateUrl: './mes-champions.html',
  styleUrl: './mes-champions.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MesChampions {
  private readonly api = inject(StatsChampionsApi);
  private readonly synchro = inject(SynchroParties);

  /** Période des statistiques, suivie par la carte. */
  readonly periode = input.required<PlayerStatsQuery>();
  /** Change à chaque mise à jour des statistiques. */
  readonly version = input.required<number>();

  protected readonly types: OptionFiltre<FiltreParties>[] = [
    { valeur: null, libelle: 'Toutes' },
    { valeur: 'SoloDuo', libelle: 'Solo/Duo' },
    { valeur: 'Flex', libelle: 'Flex' },
    { valeur: 'Normal', libelle: 'Normale' },
  ];
  protected readonly type = signal<FiltreParties>('SoloDuo');
  protected readonly stats = signal<ChampionStats | null>(null);
  protected readonly erreur = signal<string | null>(null);
  protected readonly nombreAffiche = signal(CHAMPIONS_PAR_PAGE);

  protected readonly affiches = computed(() => this.stats()?.champions.slice(0, this.nombreAffiche()) ?? []);
  protected readonly reste = computed(() => (this.stats()?.champions.length ?? 0) > this.nombreAffiche());
  protected readonly pourcentage = formaterPourcentage;

  constructor() {
    effect(() => {
      this.periode();
      this.type();
      this.version();
      this.synchro.version();
      untracked(() => this.charger());
    });
  }

  protected choisir(type: FiltreParties): void {
    this.type.set(type);
    this.nombreAffiche.set(CHAMPIONS_PAR_PAGE);
  }

  protected voirPlus(): void {
    this.nombreAffiche.update((nombre) => nombre + CHAMPIONS_PAR_PAGE);
  }

  private charger(): void {
    const type = this.type();
    this.api.lire({ ...this.periode(), queue: type }).subscribe({
      next: (stats) => {
        // Une réponse en retard pour un type que le joueur a quitté est ignorée.
        if (type === this.type()) {
          this.stats.set(stats);
          this.erreur.set(null);
        }
      },
      error: (e) => this.erreur.set(messagePour(lireProblemDetails(e))),
    });
  }
}
