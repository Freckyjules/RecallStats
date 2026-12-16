import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { dateFrancaise } from '../../../../shared/format/format';
import { ecartDuPoint, rangDuPoint, resultatDuPoint } from '../../models/detail-point';
import { CADRE_EMBLEME, PALIERS, TAILLE_PALIER, palierDuScore } from '../../models/paliers';
import { RankAxisMark, RankPoint } from '../../models/rank-history';

const LARGEUR = 640;
const HAUTEUR = 260;
const MARGE = { haut: 16, droite: 16, bas: 28, gauche: 118 };
const MAX_REPERES = 6;
/** Hauteur sous laquelle un palier à peine entamé n'a pas la place pour son nom. */
const HAUTEUR_NOM = 22;
/** Largeur d'un caractère des noms de jour, pour savoir s'ils tiennent sous leur bande. */
const LARGEUR_CARACTERE = 6;
const JOURS_SEMAINE = ['dim', 'lun', 'mar', 'mer', 'jeu', 'ven', 'sam'];
const MOIS = ['janv.', 'févr.', 'mars', 'avr.', 'mai', 'juin', 'juil.', 'août', 'sept.', 'oct.', 'nov.', 'déc.'];
/** Au-delà, les bandes seraient trop fines : on passe du jour à la semaine, puis au mois. */
const MAX_BANDES = 16;

/** Découpage des bandes : la clé regroupe les points, les noms vont du plus long au plus court. */
interface Unite {
  cle: (date: Date) => string;
  noms: (date: Date) => string[];
}

const UN_JOUR_MS = 86_400_000;

/** Date d'un point, à midi, pour que le jour ne bascule pas selon le fuseau. */
const dateDuJour = (jour: string) => new Date(`${jour}T12:00:00`);

const deuxChiffres = (n: number) => String(n).padStart(2, '0');

const UNITES: Unite[] = [
  { cle: (d) => d.toDateString(), noms: (d) => [`${JOURS_SEMAINE[d.getDay()]} ${d.getDate()}`, `${d.getDate()}`] },
  {
    // Une semaine commence le lundi ; elle porte le nom de ce lundi.
    cle: (d) => lundi(d).toDateString(),
    noms: (d) => {
      const l = lundi(d);
      return [`${deuxChiffres(l.getDate())}/${deuxChiffres(l.getMonth() + 1)}`];
    },
  },
  { cle: (d) => `${d.getFullYear()}-${d.getMonth()}`, noms: (d) => [MOIS[d.getMonth()]] },
];

function lundi(date: Date): Date {
  const l = new Date(date);
  l.setDate(date.getDate() - ((date.getDay() + 6) % 7));
  return l;
}

/** Début de Master, où les LP s'ajoutent sans limite. */
const SOMMET = (PALIERS.length - 1) * TAILLE_PALIER;

let prochainId = 0;

/** Bande d'un jour joué sous la courbe, avec son nom quand il a la place. */
export interface BandeJour {
  debut: number;
  fin: number;
  grisee: boolean;
  nom: string;
}

interface PointPlace {
  point: RankPoint;
  x: number;
  y: number;
}

/** Courbe du rang : ligne continue à la couleur du palier, emblèmes sur l'axe, détail au survol. */
@Component({
  selector: 'app-courbe-rang',
  templateUrl: './courbe-rang.html',
  styleUrl: './courbe-rang.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CourbeRang {
  /** Points, du plus ancien au plus récent ; au moins deux. */
  readonly points = input.required<RankPoint[]>();
  /** Repères de l'axe vertical. */
  readonly axe = input.required<RankAxisMark[]>();
  /** Un point par jour : l'axe devient un calendrier, chaque jour a la même largeur, joué ou non. */
  readonly parJour = input(false);

  protected readonly largeur = LARGEUR;
  protected readonly hauteur = HAUTEUR;
  protected readonly marge = MARGE;
  protected readonly cadreEmbleme = CADRE_EMBLEME;
  /** Dégradé propre à cette courbe : deux courbes sur la page ne partagent pas le leur. */
  protected readonly idCouleurs = `couleurs-rang-${prochainId++}`;
  protected readonly survole = signal<number | null>(null);

  protected readonly dateFrancaise = dateFrancaise;
  protected readonly rangDuPoint = rangDuPoint;
  protected readonly ecartDuPoint = ecartDuPoint;
  protected readonly resultatDuPoint = resultatDuPoint;

  private readonly echelle = computed(() => {
    const scores = [...this.points().map((p) => p.score), ...this.axe().map((m) => m.score)];
    const min = Math.min(...scores);
    const max = Math.max(...scores);
    const ecart = Math.max(max - min, 20);
    // La marge ne déborde pas sur un palier où le joueur n'est pas allé.
    return {
      min: Math.max(min - ecart * 0.08, Math.floor(min / TAILLE_PALIER) * TAILLE_PALIER),
      max: max >= SOMMET ? max + ecart * 0.08 : Math.min(max + ecart * 0.08, (Math.floor(max / TAILLE_PALIER) + 1) * TAILLE_PALIER),
    };
  });

  protected readonly places = computed<PointPlace[]>(() => {
    const points = this.points();
    if (this.parJour()) {
      const premier = dateDuJour(points[0].date).getTime();
      return points.map((point) => ({ point, x: this.xDuJour((dateDuJour(point.date).getTime() - premier) / UN_JOUR_MS), y: this.y(point.score) }));
    }
    const pas = (LARGEUR - MARGE.gauche - MARGE.droite) / Math.max(points.length - 1, 1);
    return points.map((point, i) => ({ point, x: MARGE.gauche + i * pas, y: this.y(point.score) }));
  });

  /** Nombre de jours du calendrier, du premier point au dernier. */
  private readonly nombreDeJours = computed(() => {
    const points = this.points();
    return Math.round((dateDuJour(points[points.length - 1].date).getTime() - dateDuJour(points[0].date).getTime()) / UN_JOUR_MS);
  });

  /**
   * Créneaux de l'axe du temps : un par partie, ou un par jour du calendrier en affichage par jour, joué ou non.
   * Chacun a la même largeur.
   */
  private readonly creneaux = computed(() => {
    const places = this.places();
    if (!this.parJour()) {
      return places.map((p) => ({ date: dateDuJour(p.point.date), x: p.x }));
    }
    const premier = dateDuJour(places[0].point.date);
    return Array.from({ length: this.nombreDeJours() + 1 }, (_, i) => {
      const date = new Date(premier);
      date.setDate(premier.getDate() + i);
      return { date, x: this.xDuJour(i) };
    });
  });

  protected readonly ligne = computed(() =>
    this.places().map((p, i) => `${i === 0 ? 'M' : 'L'}${p.x.toFixed(1)},${p.y.toFixed(1)}`).join(' '),
  );

  protected readonly aire = computed(() => {
    const places = this.places();
    const bas = HAUTEUR - MARGE.bas;
    return `${this.ligne()} L${places[places.length - 1].x.toFixed(1)},${bas} L${places[0].x.toFixed(1)},${bas} Z`;
  });

  /** Couleurs de la ligne selon la hauteur, sans fondu : la couleur change pile au changement de palier. */
  protected readonly couleurs = computed(() => ({
    bas: this.y(0),
    haut: this.y(PALIERS.length * TAILLE_PALIER),
    arrets: PALIERS.flatMap(({ couleur }, i) => [
      { position: i / PALIERS.length, couleur },
      { position: (i + 1) / PALIERS.length, couleur },
    ]),
  }));

  /** Paliers traversés, dans la hauteur visible. */
  private readonly paliers = computed(() => {
    const { min, max } = this.echelle();
    return PALIERS.map((palier, i) => {
      const haut = i === PALIERS.length - 1 ? MARGE.haut : Math.max(this.y((i + 1) * TAILLE_PALIER), MARGE.haut);
      return { palier, debut: i * TAILLE_PALIER, haut, bas: Math.min(this.y(i * TAILLE_PALIER), HAUTEUR - MARGE.bas) };
    }).filter(({ debut }, i) => debut < max && (i === PALIERS.length - 1 || debut + TAILLE_PALIER > min));
  });

  /** Lignes horizontales : les changements de palier, ou les divisions quand la courbe traverse peu de paliers. */
  protected readonly lignes = computed(() =>
    this.parPalier() ? this.paliers().filter(({ debut }) => debut > this.echelle().min).map(({ bas }) => bas) : this.divisions().map(({ y }) => y),
  );

  /** Noms de l'axe, chacun avec son emblème. */
  protected readonly reperes = computed(() =>
    this.parPalier()
      ? this.paliers()
          .filter(({ haut, bas }) => bas - haut >= HAUTEUR_NOM)
          .map(({ palier, haut, bas }) => ({ label: palier.libelle, palier, y: (haut + bas) / 2 }))
      : this.divisions(),
  );

  private readonly parPalier = computed(() => this.paliers().length > 2);

  /** Divisions visibles : une sur deux, trois… quand la courbe en traverse beaucoup. */
  private readonly divisions = computed(() => {
    const axe = this.axe();
    const saut = Math.ceil(axe.length / MAX_REPERES);
    return axe.filter((_, i) => i % saut === 0).map(({ label, score }) => ({ label, palier: palierDuScore(score), y: this.y(score) }));
  });

  /**
   * Une bande par jour (ou par semaine, par mois quand les jours sont trop nombreux) : la bande va de la moitié
   * de l'écart avant son premier créneau à la moitié de l'écart après son dernier. Un nom qui chevaucherait le
   * précédent est raccourci, ou retiré.
   */
  protected readonly jours = computed<BandeJour[]>(() => {
    const places = this.creneaux();
    const dates = places.map((p) => p.date);
    const unite = UNITES.find((u) => this.nombreDeGroupes(dates, u) <= MAX_BANDES) ?? UNITES[UNITES.length - 1];
    const demiPas = places.length > 1 ? (places[1].x - places[0].x) / 2 : 0;

    const bandes: BandeJour[] = [];
    let premier = 0;
    let finDernierNom = -Infinity;
    places.forEach((place, i) => {
      if (i < places.length - 1 && unite.cle(dates[i + 1]) === unite.cle(dates[i])) {
        return;
      }
      const debut = Math.max(places[premier].x - demiPas, MARGE.gauche);
      const fin = Math.min(place.x + demiPas, LARGEUR - MARGE.droite);
      const milieu = (debut + fin) / 2;
      const nom =
        unite.noms(dates[premier]).find((n) => {
          const demiLargeur = (n.length * LARGEUR_CARACTERE) / 2;
          return milieu - demiLargeur >= finDernierNom + 4 && milieu + demiLargeur <= LARGEUR;
        }) ?? '';
      if (nom) {
        finDernierNom = milieu + (nom.length * LARGEUR_CARACTERE) / 2;
      }
      bandes.push({ debut, fin, grisee: bandes.length % 2 === 0, nom });
      premier = i + 1;
    });
    return bandes;
  });

  protected readonly dernier = computed(() => this.places()[this.places().length - 1]);

  protected readonly couleurDuPoint = (point: RankPoint) => palierDuScore(point.score).couleur;

  protected readonly placeSurvolee = computed(() => {
    const i = this.survole();
    return i === null ? null : this.places()[i];
  });

  /** Position de l'infobulle, en pourcentage de la courbe, gardée à l'intérieur. */
  protected readonly positionInfobulle = computed(() => {
    const place = this.placeSurvolee();
    if (!place) {
      return null;
    }
    const gauche = (place.x / LARGEUR) * 100;
    const haut = (place.y / HAUTEUR) * 100;

    // Un point dans le haut de la courbe a son infobulle en dessous, pour qu'elle ne déborde pas sur les filtres.
    return { gauche: Math.min(Math.max(gauche, 12), 78), haut, dessous: haut < 45 };
  });

  /** Le réticule s'accroche au point le plus proche du pointeur, sans qu'il faille viser la ligne. */
  protected suivre(evenement: PointerEvent): void {
    const svg = evenement.currentTarget as SVGSVGElement;
    const cadre = svg.getBoundingClientRect();
    const x = ((evenement.clientX - cadre.left) / cadre.width) * LARGEUR;
    let plusProche = 0;
    this.places().forEach((p, i) => {
      if (Math.abs(p.x - x) < Math.abs(this.places()[plusProche].x - x)) {
        plusProche = i;
      }
    });
    this.survole.set(plusProche);
  }

  protected quitter(): void {
    this.survole.set(null);
  }

  /** Au clavier : les flèches passent d'un point à l'autre. */
  protected naviguer(evenement: KeyboardEvent): void {
    const dernier = this.places().length - 1;
    const actuel = this.survole() ?? dernier;
    if (evenement.key === 'ArrowLeft') {
      this.survole.set(Math.max(actuel - 1, 0));
      evenement.preventDefault();
    } else if (evenement.key === 'ArrowRight') {
      this.survole.set(Math.min(actuel + 1, dernier));
      evenement.preventDefault();
    }
  }

  private xDuJour(jour: number): number {
    return MARGE.gauche + (jour / Math.max(this.nombreDeJours(), 1)) * (LARGEUR - MARGE.gauche - MARGE.droite);
  }

  private nombreDeGroupes(dates: Date[], unite: Unite): number {
    return dates.filter((d, i) => i === 0 || unite.cle(d) !== unite.cle(dates[i - 1])).length;
  }

  private y(score: number): number {
    const { min, max } = this.echelle();
    const hauteurUtile = HAUTEUR - MARGE.haut - MARGE.bas;
    return MARGE.haut + (1 - (score - min) / (max - min)) * hauteurUtile;
  }
}
