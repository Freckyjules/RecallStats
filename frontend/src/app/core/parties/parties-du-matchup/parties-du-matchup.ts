import { HttpClient, HttpParams } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, input, linkedSignal, signal, untracked } from '@angular/core';
import { Subscription } from 'rxjs';
import { formaterDuree, ilYA } from '../../../shared/format/format';
import { Portrait } from '../../../shared/ui/portrait/portrait';
import { SynchroParties } from '../../synchro/synchro-parties';
import { ChampionJeu, DetailFaceAFace, MatchupDesParties, ListePartiesDuMatchup, PartieDuMatchup } from '../partie-matchup';

/** Nombre de parties montrées à l'ouverture, puis ajoutées par « Voir 5 de plus ». */
export const PAGE_MATCHUP = 5;

/** Mes dernières parties d'un matchup, en miroir : moi à gauche, les équipes au centre, mon adversaire à droite. */
@Component({
  selector: 'app-parties-du-matchup',
  imports: [Portrait],
  templateUrl: './parties-du-matchup.html',
  styleUrl: './parties-du-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PartiesDuMatchup {
  private readonly http = inject(HttpClient);
  private readonly synchro = inject(SynchroParties);
  private lecture: Subscription | undefined;

  /** Le matchup affiché par la page. */
  readonly matchup = input.required<MatchupDesParties>();
  /** Nom français de l'adversaire, pour le titre. */
  readonly nomAdversaire = input.required<string>();

  protected readonly liste = signal<ListePartiesDuMatchup | null>(null);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal(false);
  // Un autre matchup repart des 5 dernières parties.
  private readonly nombre = linkedSignal({ source: this.matchup, computation: () => PAGE_MATCHUP });

  protected readonly duree = formaterDuree;

  constructor() {
    effect(() => {
      this.matchup();
      this.synchro.version();
      untracked(() => this.charger());
    });
    inject(DestroyRef).onDestroy(() => this.lecture?.unsubscribe());
  }

  protected voirPlus(): void {
    this.nombre.update((n) => n + PAGE_MATCHUP);
    this.charger();
  }

  protected resultat(partie: PartieDuMatchup): string {
    return partie.isRemake ? 'Remake' : partie.win ? 'Victoire' : 'Défaite';
  }

  protected anciennete(partie: PartieDuMatchup): string {
    return ilYA(new Date(partie.gameEndAt), new Date());
  }

  /** Les deux équipes, la mienne d'abord. */
  protected equipes(partie: PartieDuMatchup, details: DetailFaceAFace): [ChampionJeu[], ChampionJeu[]] {
    const bleueEstMienne = details.blueTeam.some((c) => c.id === partie.champion.id);
    return bleueEstMienne ? [details.blueTeam, details.redTeam] : [details.redTeam, details.blueTeam];
  }

  protected contour(partie: PartieDuMatchup, champion: ChampionJeu, mienne: boolean): 'moi' | 'adverse' | null {
    if (mienne) {
      return champion.id === partie.champion.id ? 'moi' : null;
    }
    return champion.id === partie.opponent?.id ? 'adverse' : null;
  }

  private charger(): void {
    this.lecture?.unsubscribe();
    const { championId, opponentId, role } = this.matchup();
    const params = new HttpParams().set('championId', championId).set('opponentId', opponentId).set('role', role).set('count', this.nombre());
    this.enCours.set(true);
    this.lecture = this.http.get<ListePartiesDuMatchup>('/api/games', { params }).subscribe({
      next: (liste) => {
        this.liste.set(liste);
        this.erreur.set(false);
        this.enCours.set(false);
      },
      // Les parties déjà affichées restent : on ne prévient que de l'échec.
      error: () => {
        this.erreur.set(true);
        this.enCours.set(false);
      },
    });
  }
}
