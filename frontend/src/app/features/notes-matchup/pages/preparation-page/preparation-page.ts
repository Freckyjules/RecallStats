import { ChangeDetectionStrategy, Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { ChoixMatchup } from '../../components/choix-matchup/choix-matchup';
import { ListeMatchups } from '../../components/liste-matchups/liste-matchups';
import { MatchupOverview } from '../../models/resume-matchup';
import { MatchupsApi } from '../../services/matchups';

const PAS = 10;

/** Page « Préparer un matchup » : recherche, matchups difficiles, points forts et matchups les plus joués. */
@Component({
  selector: 'app-preparation-page',
  imports: [ChoixMatchup, ListeMatchups, RouterLink],
  templateUrl: './preparation-page.html',
  styleUrl: './preparation-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PreparationPage {
  private readonly api = inject(MatchupsApi);
  protected readonly synchro = inject(SynchroParties);
  protected readonly compte = inject(CompteAffiche).joueur;

  protected readonly vue = signal<MatchupOverview | null>(null);
  protected readonly erreur = signal(false);
  private readonly nombre = signal(PAS);
  /** Le rôle que le joueur joue le plus, d'après son premier matchup. */
  protected readonly roleHabituel = computed(() => this.vue()?.mostPlayed[0]?.role ?? null);

  constructor() {
    effect(() => {
      const nombre = this.nombre();
      this.synchro.version();
      if (this.compte()) {
        untracked(() => this.charger(nombre));
      }
    });
  }

  protected voirPlus(): void {
    this.nombre.update((n) => n + PAS);
  }

  private charger(nombre: number): void {
    this.api.vueEnsemble(nombre).subscribe({
      next: (vue) => {
        // Une réponse demandée avant « Voir plus » ne raccourcit pas la liste.
        if (nombre === this.nombre()) {
          this.vue.set(vue);
          this.erreur.set(false);
        }
      },
      error: () => this.erreur.set(true),
    });
  }
}
