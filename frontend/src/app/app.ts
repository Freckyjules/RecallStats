import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { EnTete } from './core/layout/en-tete/en-tete';
import { SuiviPartie } from './core/partie/suivi-partie';
import { SynchroParties } from './core/synchro/synchro-parties';
import { PropositionNote } from './features/notes-matchup/components/proposition-note/proposition-note';

/** Coquille de l'application : en-tête et page courante. */
@Component({
  imports: [RouterOutlet, EnTete, PropositionNote],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly suivi = inject(SuiviPartie);

  constructor() {
    const synchro = inject(SynchroParties);
    synchro.demarrer();
    this.suivi.demarrer();
    inject(DestroyRef).onDestroy(() => {
      synchro.arreter();
      this.suivi.arreter();
    });
  }
}
