import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { ImportRangApi } from '../../services/import-rang';

/** Import de l'historique de rang du joueur affiché, lu par l'application PC sur LeagueOfGraphs. */
@Component({
  selector: 'app-import-rang',
  templateUrl: './import-rang.html',
  styleUrl: './import-rang.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ImportRang {
  private readonly pont = window.recallStats;
  private readonly api = inject(ImportRangApi);

  protected readonly disponible = this.pont !== undefined;
  protected readonly joueur = inject(CompteAffiche).joueur;
  protected readonly enCours = signal(false);
  protected readonly message = signal('');
  protected readonly erreur = signal('');

  protected async importer(): Promise<void> {
    const joueur = this.joueur();
    if (!this.pont || !joueur || this.enCours()) {
      return;
    }
    this.enCours.set(true);
    this.message.set('');
    this.erreur.set('');

    try {
      const lecture = await this.pont.readRankHistory(joueur);
      if (lecture?.status === 'read') {
        const { added, ignored } = await firstValueFrom(this.api.importer(lecture.points));
        this.message.set(`Relevés importés : ${added}. Écartés (doublons ou déjà suivis) : ${ignored}.`);
      } else if (lecture?.status === 'cancelled') {
        this.message.set('Import annulé.');
      } else {
        this.erreur.set("Ce profil n'a pas été trouvé sur LeagueOfGraphs.");
      }
    } catch {
      this.erreur.set("L'historique n'a pas pu être importé.");
    } finally {
      this.enCours.set(false);
    }
  }
}
