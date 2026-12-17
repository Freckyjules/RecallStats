import { ChangeDetectionStrategy, Component, OnInit, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { lireProblemDetails } from '../../../../core/api/problem-details';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { CarteCompte } from '../../components/carte-compte/carte-compte';
import { FormulaireCompte } from '../../components/formulaire-compte/formulaire-compte';
import { JoueursSuivis } from '../../components/joueurs-suivis/joueurs-suivis';
import { Statistiques } from '../../components/statistiques/statistiques';
import { Region, TrackAccountRequest, TrackedAccount } from '../../models/tracked-account';
import { CompteSuivi } from '../../services/compte-suivi';
import { CODE_AUCUN_COMPTE, messagePour } from '../../services/messages-erreur';

type Etat = 'chargement' | 'formulaire' | 'compte' | 'erreur';

/** Écran du compte suivi : demande le Riot ID tant qu'aucun compte n'est choisi sur cet appareil, sinon affiche le compte. */
@Component({
  selector: 'app-compte-page',
  imports: [CarteCompte, FormulaireCompte, JoueursSuivis, Statistiques],
  templateUrl: './compte-page.html',
  styleUrl: './compte-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ComptePage implements OnInit {
  /** Ouverte depuis le compte de l'en-tête : la page propose tout de suite un autre compte, puis revient aux statistiques. */
  readonly changer = input(false);

  private readonly router = inject(Router);
  private readonly compteSuivi = inject(CompteSuivi);
  private readonly compteAffiche = inject(CompteAffiche);
  private readonly suivi = inject(SuiviPartie);
  private readonly synchro = inject(SynchroParties);

  protected readonly etat = signal<Etat>('chargement');
  protected readonly serveurs = signal<Region[]>([]);
  protected readonly compte = signal<TrackedAccount | null>(null);
  protected readonly joueurs = signal<TrackedAccount[]>([]);
  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);

  ngOnInit(): void {
    this.charger();
  }

  protected charger(): void {
    this.etat.set('chargement');
    this.erreur.set(null);
    this.compteSuivi.serveurs().subscribe({
      next: (serveurs) => {
        this.serveurs.set(serveurs);
        if (!this.compteAffiche.joueur()) {
          this.ouvrirFormulaire();
          return;
        }
        if (this.changer()) {
          this.compte.set({ ...this.compteAffiche.joueur()!, ...decouper(this.compteAffiche.joueur()!.riotId) });
          this.ouvrirFormulaire();
          return;
        }
        this.compteSuivi.lire().subscribe({
          next: (compte) => this.afficherCompte(compte),
          error: (e) => {
            const probleme = lireProblemDetails(e);
            if (probleme.code === CODE_AUCUN_COMPTE) {
              this.ouvrirFormulaire();
            } else {
              this.echecChargement(messagePour(probleme));
            }
          },
        });
      },
      error: (e) => this.echecChargement(messagePour(lireProblemDetails(e))),
    });
  }

  protected declarer(demande: TrackAccountRequest): void {
    this.enCours.set(true);
    this.erreur.set(null);
    this.compteSuivi.declarer(demande).subscribe({
      next: (compte) => {
        this.enCours.set(false);

        // Retenu avant l'affichage : les écrans du compte demandent aussitôt ses données.
        this.compteAffiche.choisir(compte);
        this.afficherCompte(compte);

        // Nouveau compte : ses parties se lisent tout de suite, sans attendre la prochaine vérification.
        this.suivi.relancer();
        this.synchro.relancer();
        if (this.changer()) {
          void this.router.navigateByUrl('/');
        }
      },
      error: (e) => {
        this.enCours.set(false);
        this.erreur.set(messagePour(lireProblemDetails(e)));
      },
    });
  }

  protected changerDeCompte(): void {
    this.erreur.set(null);
    this.ouvrirFormulaire();
  }

  protected annuler(): void {
    this.erreur.set(null);
    if (this.changer()) {
      void this.router.navigateByUrl('/');
      return;
    }
    this.etat.set('compte');
  }

  /** La liste n'est qu'un raccourci : si elle ne se charge pas, le formulaire suffit. */
  private ouvrirFormulaire(): void {
    this.etat.set('formulaire');
    this.compteSuivi.tous().subscribe({ next: (joueurs) => this.joueurs.set(joueurs), error: () => this.joueurs.set([]) });
  }

  private afficherCompte(compte: TrackedAccount): void {
    this.compte.set(compte);
    this.etat.set('compte');
  }

  private echecChargement(message: string): void {
    this.erreur.set(message);
    this.etat.set('erreur');
  }
}


/** Pseudo et tag d'un Riot ID, pour présenter le compte affiché sans le redemander à l'API. */
function decouper(riotId: string): { gameName: string; tagLine: string } {
  const [gameName, tagLine = ''] = riotId.split('#');
  return { gameName, tagLine };
}
