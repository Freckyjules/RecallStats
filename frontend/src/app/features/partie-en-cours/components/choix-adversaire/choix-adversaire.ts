import { ChangeDetectionStrategy, Component, input, output, signal } from '@angular/core';
import { Champion, LaneRole } from '../../../../core/partie/live-game';
import { Filtres, OptionFiltre } from '../../../../shared/ui/filtres/filtres';
import { Portrait } from '../../../../shared/ui/portrait/portrait';

/** Adversaire choisi, avec mon rôle quand le jeu ne le donne pas. */
export interface ChoixAdversaireFait {
  championId: string;
  role: LaneRole | null;
}

/** Les cinq champions ennemis, parmi lesquels choisir son adversaire. */
@Component({
  selector: 'app-choix-adversaire',
  imports: [Filtres, Portrait],
  templateUrl: './choix-adversaire.html',
  styleUrl: './choix-adversaire.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChoixAdversaire {
  /** Champions ennemis. */
  readonly ennemis = input.required<Champion[]>();
  /** Adversaire actuel, s'il y en a un. */
  readonly actuel = input<string | null>(null);
  /** Mon rôle est inconnu : il faut le choisir d'abord. */
  readonly roleInconnu = input(false);

  /** Le joueur désigne son adversaire. */
  readonly choisir = output<ChoixAdversaireFait>();

  protected readonly roles: OptionFiltre<LaneRole>[] = [
    { valeur: 'Top', libelle: 'Top' },
    { valeur: 'Jungle', libelle: 'Jungle' },
    { valeur: 'Mid', libelle: 'Mid' },
    { valeur: 'Adc', libelle: 'ADC' },
    { valeur: 'Support', libelle: 'Support' },
  ];
  protected readonly role = signal<LaneRole | null>(null);
}
