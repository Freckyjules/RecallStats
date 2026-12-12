import { ChangeDetectionStrategy, Component, effect, inject, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { dateFrancaise } from '../../../../shared/format/format';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { RecentGame } from '../../models/note';
import { messageNote } from '../../services/messages-notes';
import { NotesApi } from '../../services/notes';
import { EditeurNote } from '../editeur-note/editeur-note';
import { ListeNotes } from '../liste-notes/liste-notes';

/** Dernières parties du compte suivi : écrire, relire ou corriger la note de chacune. */
@Component({
  selector: 'app-dernieres-parties',
  imports: [EditeurNote, ListeNotes, Portrait, RouterLink],
  templateUrl: './dernieres-parties.html',
  styleUrl: './dernieres-parties.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DernieresParties {
  private readonly api = inject(NotesApi);
  private readonly synchro = inject(SynchroParties);
  private readonly suivi = inject(SuiviPartie);

  protected readonly parties = signal<RecentGame[]>([]);
  /** Partie dont la note est ouverte. */
  protected readonly ouverte = signal<string | null>(null);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);
  protected readonly dateFrancaise = dateFrancaise;

  constructor() {
    effect(() => {
      // Une partie vient d'être lue, ou la note proposée vient d'être écrite ou écartée.
      this.synchro.version();
      this.suivi.notesEcrites();
      untracked(() => this.charger());
    });
  }

  protected charger(): void {
    this.api.dernieresParties().subscribe({
      next: (parties) => this.parties.set(parties),
      // Sans compte suivi, il n'y a simplement pas de parties.
      error: () => this.parties.set([]),
    });
  }

  protected basculer(matchId: string): void {
    this.erreur.set(null);
    this.ouverte.update((ouverte) => (ouverte === matchId ? null : matchId));
  }

  protected ecrire(partie: RecentGame, texte: string): void {
    this.enCours.set(true);
    this.api.ecrire(partie, texte).subscribe({
      next: () => {
        this.enCours.set(false);
        this.erreur.set(null);

        // L'API a clos la proposition de note si elle portait sur cette partie.
        this.suivi.demarrer();
        this.charger();
      },
      error: (e) => {
        this.enCours.set(false);
        this.erreur.set(messageNote(lireProblemDetails(e)));
      },
    });
  }
}
