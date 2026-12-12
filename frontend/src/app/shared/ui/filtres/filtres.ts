import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

/** Une option d'un groupe de filtres. */
export interface OptionFiltre<T> {
  valeur: T;
  libelle: string;
}

/** Groupe de pastilles dont une seule est active (période, file, type de partie…). */
@Component({
  selector: 'app-filtres',
  templateUrl: './filtres.html',
  styleUrl: './filtres.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Filtres<T> {
  /** Les options proposées, dans l'ordre d'affichage. */
  readonly options = input.required<OptionFiltre<T>[]>();
  /** L'option active, `null` si rien n'est encore choisi. */
  readonly valeur = input.required<T | null>();
  /** Nom du groupe, lu par les lecteurs d'écran (ex. « Période »). */
  readonly nom = input.required<string>();

  /** Le joueur choisit une option. */
  readonly choisir = output<T>();
}
