import { ChangeDetectionStrategy, Component, effect, input, output, signal } from '@angular/core';
import { Region, TrackAccountRequest } from '../../models/tracked-account';

/** Saisie du Riot ID et du serveur ; n'appelle pas l'API, émet la demande. */
@Component({
  selector: 'app-formulaire-compte',
  templateUrl: './formulaire-compte.html',
  styleUrl: './formulaire-compte.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FormulaireCompte {
  /** Serveurs proposés. */
  readonly serveurs = input.required<Region[]>();
  /** Serveur sélectionné au départ ; à défaut, le serveur par défaut de l'API. */
  readonly serveurInitial = input<string | null>(null);
  /** Envoi en cours : bloque le bouton. */
  readonly enCours = input(false);
  /** Message d'erreur à afficher sous le formulaire. */
  readonly erreur = input<string | null>(null);
  /** Affiche le bouton « Annuler » quand un compte est déjà suivi. */
  readonly annulable = input(false);

  /** Le joueur valide sa saisie. */
  readonly declarer = output<TrackAccountRequest>();
  /** Le joueur renonce à changer de compte. */
  readonly annuler = output<void>();

  protected readonly riotId = signal('');
  protected readonly serveur = signal('');

  constructor() {
    effect(() => {
      const parDefaut = this.serveurs().find((s) => s.isDefault)?.code ?? this.serveurs()[0]?.code ?? '';
      this.serveur.set(this.serveurInitial() ?? parDefaut);
    });
  }

  protected envoyer(evenement: Event): void {
    evenement.preventDefault();
    if (this.riotId().trim() === '' || this.enCours()) {
      return;
    }
    this.declarer.emit({ riotId: this.riotId().trim(), region: this.serveur() });
  }

  protected saisirRiotId(evenement: Event): void {
    this.riotId.set((evenement.target as HTMLInputElement).value);
  }

  protected choisirServeur(evenement: Event): void {
    this.serveur.set((evenement.target as HTMLSelectElement).value);
  }
}
