import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, input, linkedSignal, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { formaterDuree, formaterLp, ilYAPrecis } from '../../../../shared/format/format';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { ListeParties as Liste, Partie } from '../../models/partie';
import { FiltreParties } from '../../models/role-stats';
import { ListePartiesApi } from '../../services/liste-parties';
import { messagePour } from '../../services/messages-erreur';

/** Nombre de parties montrées à l'ouverture, puis ajoutées par « Voir plus ». */
export const PAGE = 10;

/** Dernières parties du compte suivi, avec leur détail et leurs LP ; un clic ouvre le matchup. */
@Component({
  selector: 'app-liste-parties',
  imports: [Portrait, RouterLink],
  templateUrl: './liste-parties.html',
  styleUrl: './liste-parties.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ListeParties {
  private readonly api = inject(ListePartiesApi);
  private readonly synchro = inject(SynchroParties);
  private lecture: Subscription | undefined;

  /** Type de partie choisi, partagé avec les stats par rôle ; en changer repart des dernières parties. */
  readonly type = input.required<FiltreParties>();
  /** Change à chaque mise à jour des statistiques. */
  readonly version = input.required<number>();

  protected readonly liste = signal<Liste | null>(null);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);
  private readonly nombre = linkedSignal({ source: this.type, computation: () => PAGE });

  protected readonly duree = formaterDuree;
  protected readonly lp = formaterLp;

  constructor() {
    effect(() => {
      this.type();
      this.version();
      this.synchro.version();
      untracked(() => this.charger());
    });
    inject(DestroyRef).onDestroy(() => this.lecture?.unsubscribe());
  }

  protected voirPlus(): void {
    this.nombre.update((n) => n + PAGE);
    this.charger();
  }

  protected resultat(partie: Partie): string {
    return partie.isRemake ? 'Remake' : partie.win ? 'Victoire' : 'Défaite';
  }

  /** « il y a 8 h - 12 min ». */
  protected anciennete(partie: Partie): string {
    return ilYAPrecis(new Date(partie.gameEndAt), new Date());
  }

  /** Adresse du matchup ; `null` quand l'adversaire ou le rôle est inconnu : la partie n'est alors pas un lien. */
  protected matchup(partie: Partie): string[] | null {
    return partie.opponent && partie.role ? ['/matchup', partie.champion.id, partie.opponent.id, partie.role] : null;
  }

  private charger(): void {
    // Une réponse en retard, pour un filtre que le joueur a quitté, est abandonnée.
    this.lecture?.unsubscribe();
    this.enCours.set(true);
    this.lecture = this.api.lire(this.type(), this.nombre()).subscribe({
      next: (liste) => {
        this.liste.set(liste);
        this.erreur.set(null);
        this.enCours.set(false);
      },
      error: (e) => {
        this.erreur.set(messagePour(lireProblemDetails(e)));
        this.enCours.set(false);
      },
    });
  }
}
