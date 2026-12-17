import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map } from 'rxjs';
import { BoutonMiseAJour } from './core/layout/bouton-mise-a-jour/bouton-mise-a-jour';
import { EnTete } from './core/layout/en-tete/en-tete';
import { MiseAJour } from './core/mise-a-jour/mise-a-jour';
import { SuiviPartie } from './core/partie/suivi-partie';
import { SynchroParties } from './core/synchro/synchro-parties';

/** Pages qui prennent toute la largeur de la fenêtre : le débrief et la fiche d'un matchup. */
const PAGES_PLEINE_LARGEUR = ['/debrief/', '/matchup/', '/partie-en-cours'];

/** Coquille de l'application : en-tête et page courante. */
@Component({
  imports: [RouterOutlet, BoutonMiseAJour, EnTete],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly suivi = inject(SuiviPartie);
  protected readonly maj = inject(MiseAJour);
  private readonly router = inject(Router);

  /** Le débrief et la fiche d'un matchup prennent toute la largeur ; les autres pages restent centrées. */
  protected readonly pleineLargeur = toSignal(
    this.router.events.pipe(
      filter((e) => e instanceof NavigationEnd),
      map(() => PAGES_PLEINE_LARGEUR.some((debut) => this.router.url.startsWith(debut))),
    ),
    { initialValue: false },
  );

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
