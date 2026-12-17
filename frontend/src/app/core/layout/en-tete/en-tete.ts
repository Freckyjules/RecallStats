import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { CompteAffiche } from '../../compte/compte-affiche';
import { ProfilCompte } from '../../compte/profil-compte';

/**
 * En-tête de l'application : logo, onglets, puis à droite le compte affiché, les actions placées par l'application
 * et les paramètres. Dans l'application PC, il remplace la barre de titre de Windows.
 */
@Component({
  selector: 'app-en-tete',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './en-tete.html',
  styleUrl: './en-tete.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EnTete {
  /** Une partie est ouverte dans le jeu : le lien porte une pastille. */
  readonly enJeu = input(false);
  /** Partie terminée dont le débrief attend : l'onglet « Débrief » apparaît, avec une pastille. */
  readonly debrief = input<string | null>(null);
  /** L'application PC a des paramètres ; un navigateur n'en a pas. */
  readonly parametres = input(false);

  private readonly compte = inject(CompteAffiche);
  protected readonly profil = inject(ProfilCompte).profil;

  /** Compte affiché, avec son pseudo sans le tag ; `null` tant qu'aucun n'est choisi. */
  protected readonly joueur = computed(() => {
    const joueur = this.compte.joueur();
    return joueur ? { riotId: joueur.riotId, nom: joueur.riotId.split('#')[0] } : null;
  });
}
