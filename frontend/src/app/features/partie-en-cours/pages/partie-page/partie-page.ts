import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, DestroyRef, computed, effect, inject, signal, untracked } from '@angular/core';
import { CompteAffiche, Joueur } from '../../../../core/compte/compte-affiche';
import { ObjetsMeilleursJoueurs } from '../../../../core/objets/objets-meilleurs-joueurs';
import { MatchupDesParties } from '../../../../core/parties/partie-matchup';
import { PartiesDuMatchup } from '../../../../core/parties/parties-du-matchup/parties-du-matchup';
import { JeuLocal } from '../../../../core/partie/jeu-local';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { Matchup } from '../../../../shared/ui/matchup/matchup';
import { ObjetsMatchup } from '../../../../shared/ui/objets-matchup/objets-matchup';
import { Portrait } from '../../../../shared/ui/portrait/portrait';
import { ChoixAdversaire, ChoixAdversaireFait } from '../../components/choix-adversaire/choix-adversaire';
import { NotesPartie } from '../../components/notes-partie/notes-partie';
import { AdversaireApi } from '../../services/adversaire';

/** Écran « Partie en cours » : matchup contre l'adversaire de lane, ou raison pour laquelle aucun matchup n'est affiché. */
@Component({
  selector: 'app-partie-page',
  imports: [ChoixAdversaire, Matchup, NotesPartie, ObjetsMatchup, PartiesDuMatchup, Portrait],
  templateUrl: './partie-page.html',
  styleUrl: './partie-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PartiePage {
  private readonly http = inject(HttpClient);
  private readonly adversaire = inject(AdversaireApi);
  private readonly compteAffiche = inject(CompteAffiche);
  protected readonly synchro = inject(SynchroParties);
  protected readonly meilleurs = inject(ObjetsMeilleursJoueurs);
  protected readonly suivi = inject(SuiviPartie);
  protected readonly jeu = inject(JeuLocal);

  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);
  /** Le joueur corrige un adversaire déjà désigné. */
  protected readonly correction = signal(false);

  /** Matchup de la partie, pour mes parties précédentes ; la partie est relue toutes les quelques secondes, il ne change que si le matchup change. */
  protected readonly matchupDesParties = computed<MatchupDesParties | null>(
    () => {
      const matchup = this.suivi.partie()?.matchup;
      return matchup ? { championId: matchup.champion.id, opponentId: matchup.opponent.id, role: matchup.role } : null;
    },
    { equal: (a, b) => a?.championId === b?.championId && a?.opponentId === b?.opponentId && a?.role === b?.role },
  );

  constructor() {
    // La partie est relue toutes les quelques secondes : le service ne relance la recherche que si le matchup a vraiment changé.
    effect(() => {
      const matchup = this.suivi.partie()?.matchup;
      const cherche = matchup ? { championId: matchup.champion.id, opponentId: matchup.opponent.id, role: matchup.role } : null;
      untracked(() => this.meilleurs.suivre(cherche));
    });
    inject(DestroyRef).onDestroy(() => this.meilleurs.suivre(null));
  }

  protected choisirAdversaire(choix: ChoixAdversaireFait): void {
    this.erreur.set(null);
    this.adversaire.choisir(choix.championId, choix.role).subscribe({
      next: (partie) => {
        this.suivi.remplacer(partie);
        this.correction.set(false);
      },
      error: () => this.erreur.set("L'adversaire n'a pas pu être changé."),
    });
  }

  /** Suit le compte qui joue, sur le serveur du compte suivi jusque-là : le jeu n'annonce pas le serveur. */
  protected suivreCompte(riotId: string): void {
    this.enCours.set(true);
    this.erreur.set(null);
    const region = this.compteAffiche.joueur()?.region;
    this.http.put<Joueur>('/api/tracked-account', { riotId, region }).subscribe({
      next: (compte) => {
        this.enCours.set(false);
        this.compteAffiche.choisir(compte);
        this.suivi.demarrer();
        this.synchro.relancer();
      },
      error: () => {
        this.enCours.set(false);
        this.erreur.set("Ce compte n'a pas pu être suivi. Vérifiez son serveur depuis « Changer de compte ».");
      },
    });
  }
}
