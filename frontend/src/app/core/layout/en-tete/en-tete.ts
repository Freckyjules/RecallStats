import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

/** En-tête de l'application : logo, nom et navigation, puis les actions placées à droite par l'application. */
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
  /** L'application PC a des paramètres ; un navigateur n'en a pas. */
  readonly parametres = input(false);
}
