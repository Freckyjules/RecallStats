import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { Observable, catchError, forkJoin, map, of, switchMap } from 'rxjs';
import { Champion, LaneRole, LiveMatchup } from '../../../../core/partie/live-game';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { formaterParties, formaterPourcentage } from '../../../../shared/format/format';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { MatchupSummary } from '../../models/resume-matchup';
import { MatchupsApi } from '../../services/matchups';
import { NotesApi } from '../../services/notes';
import { ListeMatchups } from '../liste-matchups/liste-matchups';
import { RechercheChampion } from '../recherche-champion/recherche-champion';

/** Ce qui s'affiche sous la recherche, selon ce qui est rempli. */
type Resultat =
  | { etat: 'vide' }
  | { etat: 'erreur' }
  | { etat: 'matchup'; matchup: LiveMatchup; notes: number }
  | { etat: 'champions'; adversaire: Champion; champions: MatchupSummary[] };

/** Recherche d'un matchup : mon résultat contre l'adversaire, ou mes champions déjà joués contre lui si je n'ai pas choisi le mien. */
@Component({
  selector: 'app-choix-matchup',
  imports: [Filtres, ListeMatchups, Portrait, RechercheChampion],
  templateUrl: './choix-matchup.html',
  styleUrl: './choix-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChoixMatchup {
  private readonly router = inject(Router);
  private readonly api = inject(MatchupsApi);
  private readonly notes = inject(NotesApi);
  private readonly synchro = inject(SynchroParties);

  /** Rôle proposé tant que le joueur n'en choisit pas un autre. */
  readonly roleParDefaut = input<LaneRole | null>(null);

  protected readonly roles: OptionFiltre<LaneRole>[] = [
    { valeur: 'Top', libelle: 'Top' },
    { valeur: 'Jungle', libelle: 'Jungle' },
    { valeur: 'Mid', libelle: 'Mid' },
    { valeur: 'Adc', libelle: 'ADC' },
    { valeur: 'Support', libelle: 'Support' },
  ];
  protected readonly champion = signal<Champion | null>(null);
  protected readonly adversaire = signal<Champion | null>(null);
  protected readonly roleChoisi = signal<LaneRole | null>(null);
  protected readonly role = computed(() => this.roleChoisi() ?? this.roleParDefaut());
  protected readonly complet = computed(() => this.champion() !== null && this.adversaire() !== null && this.role() !== null);

  private readonly recherche = computed(() => ({
    champion: this.champion(),
    adversaire: this.adversaire(),
    role: this.role(),
    version: this.synchro.version(),
  }));
  /** Une recherche plus récente annule la précédente : une réponse en retard n'est jamais affichée. */
  protected readonly resultat = toSignal(
    toObservable(this.recherche).pipe(switchMap(({ champion, adversaire, role }) => this.chercher(champion, adversaire, role))),
    { initialValue: { etat: 'vide' } as Resultat },
  );

  protected readonly pourcentage = formaterPourcentage;
  protected readonly parties = formaterParties;

  protected ouvrir(evenement: Event): void {
    evenement.preventDefault();
    if (this.complet()) {
      void this.router.navigate(['/matchup', this.champion()!.id, this.adversaire()!.id, this.role()]);
    }
  }

  protected texteNotes(nombre: number): string {
    return nombre === 0 ? 'aucune note' : `${nombre} ${nombre > 1 ? 'notes' : 'note'}`;
  }

  private chercher(champion: Champion | null, adversaire: Champion | null, role: LaneRole | null): Observable<Resultat> {
    if (!adversaire || !role) {
      return of<Resultat>({ etat: 'vide' });
    }
    const ref = { opponentId: adversaire.id, role };
    const demande: Observable<Resultat> = champion
      ? forkJoin([this.api.lire({ championId: champion.id, ...ref }), this.notes.lister({ championId: champion.id, ...ref })]).pipe(
          map(([matchup, notes]): Resultat => ({ etat: 'matchup', matchup, notes: notes.length })),
        )
      : this.api.contre(adversaire.id, role).pipe(map((champions): Resultat => ({ etat: 'champions', adversaire, champions })));
    return demande.pipe(catchError(() => of<Resultat>({ etat: 'erreur' })));
  }
}
