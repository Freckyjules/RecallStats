import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { EnTete } from './core/layout/en-tete/en-tete';
import { SynchroParties } from './core/synchro/synchro-parties';

/** Coquille de l'application : en-tête et page courante. */
@Component({
  imports: [RouterOutlet, EnTete],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  constructor() {
    const synchro = inject(SynchroParties);
    synchro.demarrer();
    inject(DestroyRef).onDestroy(() => synchro.arreter());
  }
}
