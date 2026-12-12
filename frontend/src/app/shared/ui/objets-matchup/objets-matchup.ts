import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { formaterPourcentage } from '../../format/format';
import { Portrait } from '../portrait/portrait';

/** Objet affiché : nom et icône. */
export interface ObjetAffiche {
  id: number;
  name: string;
  imageUrl: string;
}

interface Frequence {
  pickRate: number;
  winRate: number;
}

/** Choix affiché à une place du build. */
export interface ChoixAffiche extends Frequence {
  item: ObjetAffiche;
}

/** Objets les plus joués sur un matchup. */
export interface ObjetsAffiches {
  games: number;
  builds: (Frequence & { items: ObjetAffiche[] })[];
  fourth: ChoixAffiche[];
  fifth: ChoixAffiche[];
  boots: ChoixAffiche[];
}

/** Objets les plus joués sur un matchup : enchaînements des trois premiers, puis les trois meilleurs choix pour la suite et les chaussures. */
@Component({
  selector: 'app-objets-matchup',
  imports: [Portrait],
  templateUrl: './objets-matchup.html',
  styleUrl: './objets-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ObjetsMatchup {
  /** Les objets à afficher. */
  readonly objets = input.required<ObjetsAffiches>();
  /** Avancement de la lecture des objets, vide quand tout est lu. */
  readonly avancement = input('');

  protected readonly places = computed(() =>
    [
      { titre: '4e objet', choix: this.objets().fourth },
      { titre: '5e objet', choix: this.objets().fifth },
      { titre: 'Chaussures', choix: this.objets().boots },
    ].filter((place) => place.choix.length > 0),
  );

  protected readonly pourcentage = formaterPourcentage;
}
