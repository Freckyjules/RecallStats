import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { Recherche } from '../../mise-a-jour/mise-a-jour';

/** Bouton de l'en-tête qui cherche une mise à jour, avec le résultat à sa gauche ; il propose de redémarrer quand une version est prête. */
@Component({
  selector: 'app-bouton-mise-a-jour',
  templateUrl: './bouton-mise-a-jour.html',
  styleUrl: './bouton-mise-a-jour.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BoutonMiseAJour {
  readonly recherche = input.required<Recherche | null>();
  /** Pendant une partie, une version prête attend la fin pour être proposée. */
  readonly enJeu = input(false);
  /** Version prête à installer ; `null` s'il n'y en a pas, ou pendant une partie. */
  readonly version = input<string | null>(null);
  readonly chercher = output<void>();
  readonly redemarrer = output<void>();

  protected readonly occupe = computed(() => {
    const status = this.recherche()?.status;
    return status === 'checking' || status === 'downloading';
  });

  protected readonly message = computed(() => {
    const recherche = this.recherche();
    switch (recherche?.status) {
      case 'checking':
        return 'Recherche…';
      case 'downloading':
        return `Téléchargement de la version ${recherche.version}…`;
      case 'ready':
        if (this.version()) {
          // Le bouton l'annonce déjà.
          return '';
        }
        return this.enJeu() ? `Version ${recherche.version} prête, proposée après la partie` : `Version ${recherche.version} prête`;
      case 'up-to-date':
        return `RecallStats est à jour (${recherche.version})`;
      case 'failed':
        return 'La recherche a échoué';
      default:
        return '';
    }
  });
}
