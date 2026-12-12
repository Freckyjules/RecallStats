import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { formaterPourcentage } from '../../../../shared/format/format';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { PlayerStatsQuery } from '../../models/player-stats';
import { MatchQueue, RoleStats } from '../../models/role-stats';
import { messagePour } from '../../services/messages-erreur';
import { StatsRolesApi } from '../../services/stats-roles';

/** Carte des stats par rôle : nombre de parties et pourcentage de victoires, de Top à Support. */
@Component({
  selector: 'app-stats-roles',
  imports: [Filtres],
  templateUrl: './stats-roles.html',
  styleUrl: './stats-roles.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatsRoles {
  private readonly api = inject(StatsRolesApi);
  protected readonly synchro = inject(SynchroParties);

  /** Période des statistiques, partagée avec ce tableau. */
  readonly periode = input.required<PlayerStatsQuery>();
  /** Change à chaque mise à jour des statistiques. */
  readonly version = input.required<number>();

  protected readonly types: OptionFiltre<MatchQueue>[] = [
    { valeur: 'SoloDuo', libelle: 'Solo/Duo' },
    { valeur: 'Flex', libelle: 'Flex' },
    { valeur: 'Normal', libelle: 'Normale' },
  ];
  protected readonly type = signal<MatchQueue>('SoloDuo');
  protected readonly stats = signal<RoleStats | null>(null);
  protected readonly erreur = signal<string | null>(null);
  protected readonly pourcentage = formaterPourcentage;

  constructor() {
    effect(() => {
      this.periode();
      this.version();
      this.synchro.version();
      untracked(() => this.charger());
    });
  }

  protected choisirType(type: MatchQueue): void {
    this.type.set(type);
    this.charger();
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
