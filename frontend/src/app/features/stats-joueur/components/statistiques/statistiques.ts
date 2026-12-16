import { ChangeDetectionStrategy, Component, DestroyRef, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { ilYA } from '../../../../shared/format/format';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { PlayerStats, PlayerStatsQuery, StatsPeriod } from '../../models/player-stats';
import { CODES_PERIODE, messagePour } from '../../services/messages-erreur';
import { Statistiques as StatistiquesApi } from '../../services/statistiques';
import { CarteRang } from '../carte-rang/carte-rang';
import { EvolutionRang } from '../evolution-rang/evolution-rang';
import { MesChampions } from '../mes-champions/mes-champions';
import { MesParties } from '../mes-parties/mes-parties';

/** Délai entre deux mises à jour automatiques, en attendant la détection de fin de partie (ADR 0006). */
export const DELAI_MISE_A_JOUR_MS = 2 * 60 * 1000;

/** Statistiques du compte suivi : choix de la période, cartes des files, actualisation. */
@Component({
  selector: 'app-statistiques',
  imports: [CarteRang, EvolutionRang, Filtres, MesChampions, MesParties],
  templateUrl: './statistiques.html',
  styleUrl: './statistiques.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Statistiques {
  private readonly api = inject(StatistiquesApi);

  /** Riot ID du compte suivi : les statistiques se rechargent quand il change. */
  readonly compte = input.required<string>();

  protected readonly periodes: OptionFiltre<StatsPeriod>[] = [
    { valeur: 'Season', libelle: 'Saison en cours' },
    { valeur: 'Last30Days', libelle: '30 derniers jours' },
    { valeur: 'Custom', libelle: 'Entre deux dates' },
  ];

  protected readonly periode = signal<StatsPeriod>('Season');
  protected readonly debut = signal('');
  protected readonly fin = signal('');
  protected readonly stats = signal<PlayerStats | null>(null);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);
  protected readonly erreurPeriode = signal<string | null>(null);
  protected readonly echecMiseAJour = signal(false);
  private readonly maintenant = signal(new Date());

  /** Période appliquée : celle des dernières statistiques reçues, partagée avec la courbe. */
  protected readonly periodeAppliquee = signal<PlayerStatsQuery>({ period: 'Season' });
  /** Des dates ont été choisies, mais les statistiques affichées ne les suivent pas encore. */
  protected readonly datesAAppliquer = computed(() => {
    const appliquee = this.periodeAppliquee();
    return this.periode() === 'Custom' && (appliquee.from !== this.debut() || appliquee.to !== this.fin());
  });
  /** Compteur de mises à jour réussies : la courbe se recharge après chacune. */
  protected readonly version = signal(0);

  protected readonly derniereMiseAJour = computed(() => {
    const stats = this.stats();
    return stats ? `Dernière mise à jour : ${ilYA(new Date(stats.updatedAt), this.maintenant())}` : '';
  });

  constructor() {
    effect(() => {
      this.compte();
      untracked(() => {
        this.stats.set(null);
        this.charger();
      });
    });

    const minuterie = setInterval(() => this.charger(), DELAI_MISE_A_JOUR_MS);
    const horloge = setInterval(() => this.maintenant.set(new Date()), 30_000);
    inject(DestroyRef).onDestroy(() => {
      clearInterval(minuterie);
      clearInterval(horloge);
    });
  }

  protected choisirPeriode(periode: StatsPeriod): void {
    this.periode.set(periode);
    this.erreurPeriode.set(null);
    if (periode !== 'Custom') {
      this.charger();
    }
  }

  protected saisirDebut(evenement: Event): void {
    this.debut.set((evenement.target as HTMLInputElement).value);
  }

  protected saisirFin(evenement: Event): void {
    this.fin.set((evenement.target as HTMLInputElement).value);
  }

  /** Charge les statistiques de la période choisie ; garde les précédentes si la mise à jour échoue. */
  protected charger(): void {
    this.enCours.set(true);
    const demande = this.demande();
    this.api.lire(demande).subscribe({
      next: (stats) => {
        this.enCours.set(false);
        this.stats.set(stats);
        this.periodeAppliquee.set(demande);
        this.version.update((v) => v + 1);
        this.erreur.set(null);
        this.erreurPeriode.set(null);
        this.echecMiseAJour.set(stats.refreshFailed);
        this.maintenant.set(new Date());
      },
      error: (e) => {
        this.enCours.set(false);
        const probleme = lireProblemDetails(e);
        if (probleme.code && CODES_PERIODE.includes(probleme.code)) {
          this.erreurPeriode.set(messagePour(probleme));
        } else if (this.stats()) {
          this.echecMiseAJour.set(true);
        } else {
          this.erreur.set(messagePour(probleme));
        }
      },
    });
  }

  private demande(): PlayerStatsQuery {
    const periode = this.periode();
    return periode === 'Custom' ? { period: periode, from: this.debut(), to: this.fin() } : { period: periode };
  }
}
