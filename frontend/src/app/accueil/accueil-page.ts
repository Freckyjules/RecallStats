import { ChangeDetectionStrategy, Component } from '@angular/core';
import { ComptePage } from '../features/stats-joueur/pages/compte-page/compte-page';

/** Page principale : assemble les blocs de plusieurs fonctionnalités, qui ne se connaissent pas entre elles. */
@Component({
  selector: 'app-accueil-page',
  imports: [ComptePage],
  template: `<app-compte-page />`,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccueilPage {}
