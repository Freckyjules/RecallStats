import { ChangeDetectionStrategy, Component, input, signal } from '@angular/core';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { PlayerStatsQuery } from '../../models/player-stats';
import { FiltreParties } from '../../models/role-stats';
import { ListeParties } from '../liste-parties/liste-parties';
import { StatsRoles } from '../stats-roles/stats-roles';

/** Carte « Mes parties » : un seul choix du type de partie pour les stats par rôle et les dernières parties. */
@Component({
  selector: 'app-mes-parties',
  imports: [Filtres, ListeParties, StatsRoles],
  templateUrl: './mes-parties.html',
  styleUrl: './mes-parties.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MesParties {
  /** Période des statistiques, suivie par les stats par rôle. */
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
}
