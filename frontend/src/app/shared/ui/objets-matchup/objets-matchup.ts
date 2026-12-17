import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { formaterPourcentage } from '../../format/format';
import { Filtres, OptionFiltre } from '../filtres/filtres';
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
  games: number;
  /** Assez de parties pour se fier au pourcentage de victoires. */
  isReliable: boolean;
}

/** Choix affiché à une place du build. */
export interface ChoixAffiche extends Frequence {
  item: ObjetAffiche;
}

/** Objets les plus joués sur un matchup. */
export interface ObjetsAffiches {
  games: number;
  /** Objets de départ ; absents d'une API plus ancienne. */
  starters?: ChoixAffiche[];
  builds: (Frequence & { items: ObjetAffiche[] })[];
  fourth: ChoixAffiche[];
  fifth: ChoixAffiche[];
  boots: ChoixAffiche[];
}

/** Joueurs dont on montre les objets. */
export type SourceAffichee = 'mes-objets' | 'specialistes' | 'master';

/** Objets des meilleurs joueurs, et où en est la recherche de leurs parties. */
export interface MeilleursAffiches {
  objets: ObjetsAffiches;
  /** Ex. « 5 parties trouvées, recherche en cours ». */
  compteur: string;
  avancement: string;
  /** Part déjà lue, en %, quand une longue lecture est en cours (« Master + ») ; sinon `null`. */
  progression?: number | null;
}

/** Objets les plus joués sur un matchup, par le joueur ou par les meilleurs : enchaînements des trois premiers, puis les trois meilleurs choix pour la suite et les chaussures. */
@Component({
  selector: 'app-objets-matchup',
  imports: [Filtres, NgTemplateOutlet, Portrait],
  templateUrl: './objets-matchup.html',
  styleUrl: './objets-matchup.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ObjetsMatchup {
  /** Les objets du joueur. */
  readonly objets = input.required<ObjetsAffiches>();
  /** Avancement de la lecture des objets du joueur, vide quand tout est lu. */
  readonly avancement = input('');
  /** Les objets des meilleurs joueurs ; `null` pour montrer ceux du joueur. */
  readonly meilleurs = input<MeilleursAffiches | null>(null);

  /** Le choix actif. */
  readonly source = input<SourceAffichee>('mes-objets');

  /** Le joueur choisit les objets à montrer. */
  readonly choisirSource = output<SourceAffichee>();

  protected readonly choix: OptionFiltre<SourceAffichee>[] = [
    { valeur: 'mes-objets', libelle: 'Mes objets' },
    { valeur: 'specialistes', libelle: 'Spécialistes' },
    { valeur: 'master', libelle: 'Master +' },
  ];

  protected readonly progression = computed(() => this.meilleurs()?.progression ?? null);

  protected readonly affiches = computed(() => this.meilleurs()?.objets ?? this.objets());
  protected readonly resume = computed(() => {
    const parties = this.objets().games;
    return this.meilleurs()?.compteur ?? (parties > 0 ? `Sur ${this.parties(parties)}` : '');
  });
  // Avec une barre de lecture, l'avancement s'écrit sous elle, en haut du bloc.
  protected readonly texteAvancement = computed(() => (this.progression() === null ? (this.meilleurs()?.avancement ?? this.avancement()) : ''));

  /** Explique les cartes mises en avant, ou prévient quand aucune ne repose sur assez de parties. */
  protected readonly legende = computed(() => {
    const { starters, builds, fourth, fifth, boots } = this.affiches();
    const tous = [...(starters ?? []), ...builds, ...fourth, ...fifth, ...boots];
    if (tous.length === 0) {
      return '';
    }
    return tous.some((choix) => choix.isReliable)
      ? 'En violet : au moins 10 parties, des chiffres fiables'
      : 'Moins de 10 parties pour chaque objet : chiffres à prendre avec prudence';
  });

  protected readonly departs = computed(() => this.affiches().starters ?? []);

  protected readonly places = computed(() =>
    [
      { titre: '4e objet', choix: this.affiches().fourth },
      { titre: '5e objet', choix: this.affiches().fifth },
      { titre: 'Chaussures', choix: this.affiches().boots },
    ].filter((place) => place.choix.length > 0),
  );

  protected readonly pourcentage = formaterPourcentage;

  protected parties(nombre: number): string {
    return `${nombre.toLocaleString('fr-FR')} ${nombre > 1 ? 'parties' : 'partie'}`;
  }
}
