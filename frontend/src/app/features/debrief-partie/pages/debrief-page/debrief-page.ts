import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { DebriefsPrecedents } from '../../components/debriefs-precedents/debriefs-precedents';
import { ChangementNote, Evaluation } from '../../components/evaluation/evaluation';
import { HistoriqueMatchup } from '../../../../shared/ui/historique-matchup/historique-matchup';
import { ResumePartie } from '../../components/resume-partie/resume-partie';
import { CleCritere, Debrief, DebriefRatings, notesProposees, notesVides } from '../../models/debrief';
import { Debriefs } from '../../services/debriefs';
import { messageDebrief } from '../../services/messages-debrief';

/** Longueur maximale du point clé, comme une note de matchup. */
const LONGUEUR_MAX = 500;

/** Débrief de la partie qui vient de se terminer : résumé, évaluation et point clé à retenir. */
@Component({
  selector: 'app-debrief-page',
  imports: [DebriefsPrecedents, Evaluation, HistoriqueMatchup, ResumePartie],
  templateUrl: './debrief-page.html',
  styleUrl: './debrief-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DebriefPage {
  private readonly api = inject(Debriefs);
  private readonly suivi = inject(SuiviPartie);
  private readonly router = inject(Router);

  /** Partie débriefée, prise dans l'adresse. */
  readonly matchId = input.required<string>();

  protected readonly max = LONGUEUR_MAX;
  protected readonly debrief = signal<Debrief | null>(null);
  protected readonly erreurChargement = signal<string | null>(null);
  protected readonly pointCle = signal('');
  protected readonly notes = signal<DebriefRatings>(notesVides());
  protected readonly touches = signal<ReadonlySet<CleCritere>>(new Set());
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);
  protected readonly adversaire = computed(() => this.debrief()?.game.opponent.name ?? '');

  constructor() {
    effect(() => this.charger(this.matchId()));
  }

  protected saisir(evenement: Event): void {
    const zone = evenement.target as HTMLTextAreaElement;
    const texte = zone.value.slice(0, LONGUEUR_MAX);
    if (zone.value !== texte) {
      zone.value = texte;
    }
    this.pointCle.set(texte);
    this.erreur.set(null);
  }

  protected noter({ cle, valeur }: ChangementNote): void {
    this.notes.update((notes) => ({ ...notes, [cle]: valeur }));
    this.touches.update((touches) => new Set(touches).add(cle));
    this.erreur.set(null);
  }

  protected enregistrer(): void {
    const debrief = this.debrief();
    if (!debrief || this.enCours()) {
      return;
    }
    const pointCle = this.pointCle().trim();
    this.enCours.set(true);
    this.erreur.set(null);
    this.api.enregistrer({ matchId: debrief.game.matchId, keyPoint: pointCle || null, ratings: this.notes() }).subscribe({
      next: () => {
        this.enCours.set(false);
        // L'API a clos la fin de partie : la proposition disparaît, et les notes du matchup se relisent.
        this.suivi.noteEcrite();
        void this.router.navigateByUrl('/');
      },
      error: (e) => {
        this.enCours.set(false);
        this.erreur.set(messageDebrief(lireProblemDetails(e)));
      },
    });
  }

  protected ignorer(): void {
    this.suivi.ignorerNote();
    void this.router.navigateByUrl('/');
  }

  private charger(matchId: string): void {
    this.debrief.set(null);
    this.erreurChargement.set(null);
    this.pointCle.set('');
    this.notes.set(notesVides());
    this.touches.set(new Set());
    this.api.lire(matchId).subscribe({
      next: (debrief) => {
        // Les notes proposées partent avec le débrief tant que le joueur n'y touche pas.
        this.notes.set(notesProposees(debrief.criteria));
        this.debrief.set(debrief);
      },
      error: (e) => this.erreurChargement.set(messageDebrief(lireProblemDetails(e))),
    });
  }
}
