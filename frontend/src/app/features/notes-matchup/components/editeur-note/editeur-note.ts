import { ChangeDetectionStrategy, Component, computed, input, linkedSignal, output } from '@angular/core';
import { LONGUEUR_MAX } from '../../models/note';

/** Saisie d'une note : 500 caractères au plus, compteur visible ; n'appelle pas l'API. */
@Component({
  selector: 'app-editeur-note',
  templateUrl: './editeur-note.html',
  styleUrl: './editeur-note.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EditeurNote {
  /** Texte de départ, pour modifier une note. */
  readonly initial = input('');
  /** Libellé du bouton qui ferme l'éditeur sans enregistrer. */
  readonly libelleAnnuler = input('Annuler');
  /** Raison pour laquelle la note ne peut pas encore être validée. */
  readonly attente = input<string | null>(null);
  /** Envoi en cours. */
  readonly enCours = input(false);
  /** Erreur à afficher sous le texte. */
  readonly erreur = input<string | null>(null);

  /** Le joueur valide un texte non vide. */
  readonly valider = output<string>();
  /** Le joueur renonce. */
  readonly annuler = output<void>();

  protected readonly max = LONGUEUR_MAX;
  protected readonly texte = linkedSignal(() => this.initial());
  protected readonly vide = computed(() => this.texte().trim() === '');

  protected saisir(evenement: Event): void {
    const zone = evenement.target as HTMLTextAreaElement;

    // maxlength ne borne que la frappe : un texte posé autrement est coupé ici.
    const texte = zone.value.slice(0, LONGUEUR_MAX);
    if (zone.value !== texte) {
      zone.value = texte;
    }
    this.texte.set(texte);
  }

  protected envoyer(evenement: Event): void {
    evenement.preventDefault();
    if (!this.vide() && !this.enCours() && !this.attente()) {
      this.valider.emit(this.texte().trim());
    }
  }
}
