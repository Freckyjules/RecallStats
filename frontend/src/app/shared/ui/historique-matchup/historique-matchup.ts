import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
/** Historique des débriefs d'un matchup, tel qu'affiché. */
export interface HistoriqueAffiche {
  count: number;
  wins: number;
  losses: number;
  /** Moyenne de chaque critère ; `null` s'il n'a jamais été noté. */
  averages: { key: string; label: string; average: number | null }[];
}

const MOYENNE = new Intl.NumberFormat('fr-FR', { minimumFractionDigits: 1, maximumFractionDigits: 1 });

/** Historique du matchup : débriefs et résultats, puis la moyenne de chaque critère en barre. */
@Component({
  selector: 'app-historique-matchup',
  templateUrl: './historique-matchup.html',
  styleUrl: './historique-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HistoriqueMatchup {
  readonly historique = input.required<HistoriqueAffiche>();

  protected readonly resume = computed(() => {
    const { count, wins, losses } = this.historique();
    return `${compter(count, 'débrief')} · ${compter(wins, 'victoire')} · ${compter(losses, 'défaite')}`;
  });

  protected moyenne(valeur: number | null): string {
    return valeur === null ? '--' : MOYENNE.format(valeur);
  }

  protected largeur(valeur: number | null): number {
    return valeur === null ? 0 : (valeur / 5) * 100;
  }
}

function compter(nombre: number, mot: string): string {
  return `${nombre} ${mot}${nombre > 1 ? 's' : ''}`;
}
