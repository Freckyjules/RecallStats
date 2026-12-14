import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { dateFrancaise } from '../../../../shared/format/format';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { rangDuPoint } from '../../models/detail-point';
import { CADRE_EMBLEME, palierDuRang } from '../../models/paliers';
import { PlayerStatsQuery } from '../../models/player-stats';
import { RankHistory, RankHistoryView, RankedQueue } from '../../models/rank-history';
import { EvolutionRangApi } from '../../services/evolution-rang';
import { messagePour } from '../../services/messages-erreur';
import { CourbeRang } from '../courbe-rang/courbe-rang';

/** Message affiché quand la période a moins de deux points. */
export const PAS_ASSEZ_DE_POINTS = "Pas encore assez de parties pour tracer l'évolution";

/** Carte de l'évolution du rang : choix de la file et de l'affichage, courbe, début de l'historique. */
@Component({
  selector: 'app-evolution-rang',
  imports: [Filtres, CourbeRang],
  templateUrl: './evolution-rang.html',
  styleUrl: './evolution-rang.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EvolutionRang {
  private readonly api = inject(EvolutionRangApi);

  /** Période des statistiques, partagée avec la courbe. */
  readonly periode = input.required<PlayerStatsQuery>();
  /** Change à chaque mise à jour des statistiques : un nouveau relevé a pu être pris. */
  readonly version = input.required<number>();

  protected readonly files: OptionFiltre<RankedQueue>[] = [
    { valeur: 'SoloDuo', libelle: 'Solo/Duo' },
    { valeur: 'Flex', libelle: 'Flex' },
  ];
  protected readonly affichages: OptionFiltre<RankHistoryView>[] = [
    { valeur: 'PerGame', libelle: 'Par partie' },
    { valeur: 'PerDay', libelle: 'Par jour' },
  ];

  protected readonly file = signal<RankedQueue>('SoloDuo');
  protected readonly affichage = signal<RankHistoryView>('PerGame');
  protected readonly historique = signal<RankHistory | null>(null);
  protected readonly erreur = signal<string | null>(null);
  protected readonly pasAssezDePoints = PAS_ASSEZ_DE_POINTS;

  protected readonly cadreEmbleme = CADRE_EMBLEME;
  protected readonly rangDuPoint = rangDuPoint;
  protected readonly dateFrancaise = dateFrancaise;

  /** Rang en fin de période et meilleur rang atteint pendant celle-ci, le plus récent à égalité. */
  protected readonly resume = computed(() => {
    const points = this.historique()?.points ?? [];
    if (points.length < 2) {
      return null;
    }
    const actuel = points[points.length - 1];
    const record = points.reduce((meilleur, point) => (point.score >= meilleur.score ? point : meilleur));
    return { actuel, record, embleme: palierDuRang(actuel).embleme };
  });

  protected readonly debutHistorique = computed(() => {
    const debut = this.historique()?.historyStart;
    return debut ? `Historique enregistré depuis le ${dateFrancaise(debut)}` : '';
  });

  constructor() {
    effect(() => {
      this.periode();
      this.version();
      untracked(() => this.charger());
    });
  }

  protected choisirFile(file: RankedQueue): void {
    this.file.set(file);
    this.charger();
  }

  protected choisirAffichage(affichage: RankHistoryView): void {
    this.affichage.set(affichage);
    this.charger();
  }

  private charger(): void {
    this.api.lire({ ...this.periode(), queue: this.file(), view: this.affichage() }).subscribe({
      next: (historique) => {
        this.historique.set(historique);
        this.erreur.set(null);
      },
      // Une période refusée est déjà signalée sous le choix des dates.
      error: (e) => this.erreur.set(messagePour(lireProblemDetails(e))),
    });
  }
}
