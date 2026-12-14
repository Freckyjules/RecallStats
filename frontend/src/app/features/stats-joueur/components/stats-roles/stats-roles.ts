import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { formaterPourcentage } from '../../../../shared/format/format';
import { PlayerStatsQuery } from '../../models/player-stats';
import { FiltreParties, RoleStats } from '../../models/role-stats';
import { messagePour } from '../../services/messages-erreur';
import { StatsRolesApi } from '../../services/stats-roles';

/** Stats par rôle : nombre de parties et pourcentage de victoires, de Top à Support. */
@Component({
  selector: 'app-stats-roles',
  templateUrl: './stats-roles.html',
  styleUrl: './stats-roles.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatsRoles {
  private readonly api = inject(StatsRolesApi);
  protected readonly synchro = inject(SynchroParties);

  /** Période des statistiques, partagée avec ce tableau. */
  readonly periode = input.required<PlayerStatsQuery>();
  /** Type de partie choisi, partagé avec la liste des parties. */
  readonly type = input.required<FiltreParties>();
  /** Change à chaque mise à jour des statistiques. */
  readonly version = input.required<number>();

  protected readonly stats = signal<RoleStats | null>(null);
  protected readonly erreur = signal<string | null>(null);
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
