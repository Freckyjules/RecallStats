import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** Bandeau qui propose de redémarrer l'application sur sa nouvelle version. */
@Component({
  selector: 'app-bandeau-mise-a-jour',
  templateUrl: './bandeau-mise-a-jour.html',
  styleUrl: './bandeau-mise-a-jour.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BandeauMiseAJour {
  readonly version = input.required<string>();
  readonly redemarrer = output<void>();
}
