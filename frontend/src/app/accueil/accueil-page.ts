import { ChangeDetectionStrategy, Component } from '@angular/core';
import { DernieresParties } from '../features/notes-matchup/components/dernieres-parties/dernieres-parties';
import { ComptePage } from '../features/stats-joueur/pages/compte-page/compte-page';

/** Page principale : assemble les blocs de plusieurs fonctionnalités, qui ne se connaissent pas entre elles. */
@Component({
  selector: 'app-accueil-page',
  imports: [ComptePage, DernieresParties],
  template: `
    <app-compte-page />
    <app-dernieres-parties />
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccueilPage {}
