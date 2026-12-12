import { HttpClient } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { switchMap } from 'rxjs';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { Portrait } from '../../../../shared/ui/portrait/portrait';

/** Écran « Partie en cours » : champion joué, ou raison pour laquelle aucun matchup n'est affiché. */
@Component({
  selector: 'app-partie-page',
  imports: [Portrait],
  templateUrl: './partie-page.html',
  styleUrl: './partie-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PartiePage {
  private readonly http = inject(HttpClient);
  private readonly synchro = inject(SynchroParties);
  protected readonly suivi = inject(SuiviPartie);

  protected readonly enCours = signal(false);
  protected readonly erreur = signal<string | null>(null);

  /** Suit le compte qui joue, sur le serveur du compte suivi jusque-là : le jeu n'annonce pas le serveur. */
  protected suivreCompte(riotId: string): void {
    this.enCours.set(true);
    this.erreur.set(null);
    this.http
      .get<{ region: string }>('/api/tracked-account')
      .pipe(switchMap(({ region }) => this.http.put('/api/tracked-account', { riotId, region })))
      .subscribe({
        next: () => {
          this.enCours.set(false);
          this.suivi.demarrer();
          this.synchro.demarrer();
        },
        error: () => {
          this.enCours.set(false);
          this.erreur.set("Ce compte n'a pas pu être suivi. Vérifiez son serveur depuis « Changer de compte ».");
        },
      });
  }
}
