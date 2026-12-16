import { ChangeDetectionStrategy, Component, computed, input, linkedSignal } from '@angular/core';

/** Portrait d'un champion, rond par défaut ; affiche son initiale quand l'image est indisponible. */
@Component({
  selector: 'app-portrait',
  template: `
    @if (image()) {
      <img [src]="image()" [alt]="nom()" [width]="taille()" [height]="taille()" (error)="image.set('')" />
    } @else {
      <span class="initiale" role="img" [attr.aria-label]="nom()">{{ initiale() }}</span>
    }
  `,
  styleUrl: './portrait.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '[style.width.px]': 'taille()',
    '[style.height.px]': 'taille()',
    '[class.adverse]': 'adverse()',
    '[class.carre]': 'carre()',
    '[class.contour-moi]': "contour() === 'moi'",
    '[class.contour-adverse]': "contour() === 'adverse'",
  },
})
export class Portrait {
  /** Nom du champion. */
  readonly nom = input.required<string>();
  /** Adresse de l'image, vide si elle est indisponible. */
  readonly source = input('');
  /** Côté en pixels. */
  readonly taille = input(84);
  /** Cadre carré aux coins arrondis, pour les rangées d'icônes serrées. */
  readonly carre = input(false);
  /** Champion ennemi : contour « défaite », autour du portrait. */
  readonly adverse = input(false);
  /** Contour dessiné à l'intérieur du portrait, qui garde ainsi sa taille : accent pour le joueur, défaite pour l'adversaire. */
  readonly contour = input<'moi' | 'adverse' | null>(null);

  protected readonly image = linkedSignal(() => this.source());
  protected readonly initiale = computed(() => this.nom().charAt(0));
}
