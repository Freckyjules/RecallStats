import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Champion, LaneRole } from '../../../../core/partie/live-game';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { RechercheChampion } from '../recherche-champion/recherche-champion';

/** Menu de la page principale : mon champion, l'adversaire et le rôle, pour ouvrir la page du matchup. */
@Component({
  selector: 'app-choix-matchup',
  imports: [Filtres, RechercheChampion],
  templateUrl: './choix-matchup.html',
  styleUrl: './choix-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChoixMatchup {
  private readonly router = inject(Router);

  protected readonly roles: OptionFiltre<LaneRole>[] = [
    { valeur: 'Top', libelle: 'Top' },
    { valeur: 'Jungle', libelle: 'Jungle' },
    { valeur: 'Mid', libelle: 'Mid' },
    { valeur: 'Adc', libelle: 'ADC' },
    { valeur: 'Support', libelle: 'Support' },
  ];
  protected readonly champion = signal<Champion | null>(null);
  protected readonly adversaire = signal<Champion | null>(null);
  protected readonly role = signal<LaneRole | null>(null);
  protected readonly complet = computed(() => this.champion() !== null && this.adversaire() !== null && this.role() !== null);

  protected ouvrir(evenement: Event): void {
    evenement.preventDefault();
    if (this.complet()) {
      void this.router.navigate(['/matchup', this.champion()!.id, this.adversaire()!.id, this.role()]);
    }
  }
}
