import { ChangeDetectionStrategy, Component } from '@angular/core';

/** En-tête de l'application : logo et nom. */
@Component({
  selector: 'app-en-tete',
  templateUrl: './en-tete.html',
  styleUrl: './en-tete.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EnTete {}
