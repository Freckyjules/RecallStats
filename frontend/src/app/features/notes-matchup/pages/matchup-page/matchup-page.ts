import { ChangeDetectionStrategy, Component, DestroyRef, computed, effect, inject, input, signal, untracked, viewChild } from '@angular/core';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { ObjetsMeilleursJoueurs } from '../../../../core/objets/objets-meilleurs-joueurs';
import { PartiesDuMatchup } from '../../../../core/parties/parties-du-matchup/parties-du-matchup';
import { LaneRole, LiveMatchup } from '../../../../core/partie/live-game';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { Matchup } from '../../../../shared/ui/matchup/matchup';
import { ObjetsMatchup } from '../../../../shared/ui/objets-matchup/objets-matchup';
import { EditeurNote } from '../../components/editeur-note/editeur-note';
import { ListeNotes } from '../../components/liste-notes/liste-notes';
import { MatchupNote, MatchupRef } from '../../models/note';
import { MatchupsApi } from '../../services/matchups';
import { messageNote } from '../../services/messages-notes';
import { NotesApi } from '../../services/notes';

/** Page d'un matchup hors partie : historique, objets les plus joués, toutes les notes, et ajout de notes libres. */
@Component({
  selector: 'app-matchup-page',
  imports: [EditeurNote, ListeNotes, Matchup, ObjetsMatchup, PartiesDuMatchup],
  templateUrl: './matchup-page.html',
  styleUrl: './matchup-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MatchupPage {
  private readonly matchups = inject(MatchupsApi);
  private readonly notesApi = inject(NotesApi);
  protected readonly synchro = inject(SynchroParties);
  protected readonly meilleurs = inject(ObjetsMeilleursJoueurs);
  protected readonly editeur = viewChild(EditeurNote);

  /** Champion du joueur, donné par l'adresse. */
  readonly championId = input.required<string>();
  /** Champion adverse, donné par l'adresse. */
  readonly opponentId = input.required<string>();
  /** Rôle, donné par l'adresse. */
  readonly role = input.required<LaneRole>();

  protected readonly ref = computed<MatchupRef>(() => ({ championId: this.championId(), opponentId: this.opponentId(), role: this.role() }));
  protected readonly matchup = signal<LiveMatchup | null>(null);
  protected readonly notes = signal<MatchupNote[]>([]);
  protected readonly introuvable = signal(false);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);

  constructor() {
    effect(() => {
      this.ref();
      this.synchro.version();
      untracked(() => this.charger());
    });
    effect(() => {
      const ref = this.ref();
      untracked(() => this.meilleurs.suivre(ref));
    });
    inject(DestroyRef).onDestroy(() => this.meilleurs.suivre(null));
  }

  protected chargerNotes(): void {
    this.notesApi.lister(this.ref()).subscribe({ next: (notes) => this.notes.set(notes), error: () => this.notes.set([]) });
  }

  protected ajouter(texte: string): void {
    this.enCours.set(true);
    this.notesApi.ecrireLibre(this.ref(), texte).subscribe({
      next: () => {
        this.enCours.set(false);
        this.erreur.set(null);
        this.editeur()?.vider();
        this.chargerNotes();
      },
      error: (e) => {
        this.enCours.set(false);
        this.erreur.set(messageNote(lireProblemDetails(e)));
      },
    });
  }

  private charger(): void {
    this.matchups.lire(this.ref()).subscribe({
      next: (matchup) => {
        this.matchup.set(matchup);
        this.introuvable.set(false);
      },
      error: () => this.introuvable.set(true),
    });
    this.chargerNotes();
  }
}
