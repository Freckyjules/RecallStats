import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { BandeauMiseAJour } from './core/layout/bandeau-mise-a-jour/bandeau-mise-a-jour';
import { BoutonMiseAJour } from './core/layout/bouton-mise-a-jour/bouton-mise-a-jour';
import { EnTete } from './core/layout/en-tete/en-tete';
import { MiseAJour } from './core/mise-a-jour/mise-a-jour';
import { SuiviPartie } from './core/partie/suivi-partie';
import { SynchroParties } from './core/synchro/synchro-parties';
import { PropositionNote } from './features/notes-matchup/components/proposition-note/proposition-note';

/** Coquille de l'application : en-tête et page courante. */
@Component({
  imports: [RouterOutlet, BandeauMiseAJour, BoutonMiseAJour, EnTete, PropositionNote],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly suivi = inject(SuiviPartie);
  protected readonly maj = inject(MiseAJour);

  constructor() {
    const synchro = inject(SynchroParties);
    synchro.demarrer();
    this.suivi.demarrer();
    void this.maj.demarrer();
    inject(DestroyRef).onDestroy(() => {
      synchro.arreter();
      this.suivi.arreter();
      this.maj.arreter();
    });
  }
}
