import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { formaterDuree, formaterLp, ilYA } from '../../../../shared/format/format';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { FiltreParties, ListeParties as Liste, Partie } from '../../models/partie';
import { ListePartiesApi } from '../../services/liste-parties';
import { messagePour } from '../../services/messages-erreur';

/** Nombre de parties montrées à l'ouverture, puis ajoutées par « Voir plus ». */
export const PAGE = 10;

/** Dernières parties du compte suivi, avec leur détail et leurs LP ; un clic ouvre le matchup. */
@Component({
  selector: 'app-liste-parties',
  imports: [Filtres, Portrait, RouterLink],
  templateUrl: './liste-parties.html',
  styleUrl: './liste-parties.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ListeParties {
  private readonly api = inject(ListePartiesApi);
  private readonly synchro = inject(SynchroParties);
  private lecture: Subscription | undefined;

  /** Change à chaque mise à jour des statistiques. */
  readonly version = input.required<number>();

  protected readonly types: OptionFiltre<FiltreParties>[] = [
    { valeur: null, libelle: 'Toutes' },
    { valeur: 'SoloDuo', libelle: 'Solo/Duo' },
    { valeur: 'Flex', libelle: 'Flex' },
    { valeur: 'Normal', libelle: 'Normale' },
  ];
  protected readonly type = signal<FiltreParties>(null);
  protected readonly liste = signal<Liste | null>(null);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);
  private readonly nombre = signal(PAGE);

  protected readonly duree = formaterDuree;
  protected readonly lp = formaterLp;

  constructor() {
    effect(() => {
      this.version();
      this.synchro.version();
      untracked(() => this.charger());
    });
    inject(DestroyRef).onDestroy(() => this.lecture?.unsubscribe());
  }

  protected choisirType(type: FiltreParties): void {
    this.type.set(type);
    this.nombre.set(PAGE);
    this.charger();
  }

  protected voirPlus(): void {
    this.nombre.update((n) => n + PAGE);
    this.charger();
  }

  protected resultat(partie: Partie): string {
    return partie.isRemake ? 'Remake' : partie.win ? 'Victoire' : 'Défaite';
  }

  /** « Il y a 8 h · 29 min 24 s ». */
  protected moment(partie: Partie): string {
    const anciennete = ilYA(new Date(partie.gameEndAt), new Date());
    const texte = anciennete.charAt(0).toUpperCase() + anciennete.slice(1);
    return partie.details ? `${texte} · ${this.duree(partie.details.durationSeconds)}` : texte;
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
