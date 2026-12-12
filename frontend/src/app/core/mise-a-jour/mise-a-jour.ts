import { Injectable, signal } from '@angular/core';

/** L'application PC cherche elle-même les mises à jour : on lui demande seulement si une version est prête. */
export const DELAI_VERIFICATION_MS = 60_000;

/** Mise à jour de l'application PC ; sans effet dans un navigateur. */
@Injectable({ providedIn: 'root' })
export class MiseAJour {
  private readonly pont = window.recallStats;
  private minuterie: ReturnType<typeof setTimeout> | undefined;

  /** Version prête à installer ; `null` s'il n'y en a pas, ou pendant une partie. */
  readonly version = signal<string | null>(null);

  /** Vérifie tout de suite, puis toutes les minutes. */
  async demarrer(): Promise<void> {
    if (!this.pont) {
      return;
    }
    clearTimeout(this.minuterie);
    this.minuterie = setTimeout(() => void this.demarrer(), DELAI_VERIFICATION_MS);
    this.version.set(await this.pont.readyUpdate().catch(() => null));
  }

  /** Arrête de vérifier. */
  arreter(): void {
    clearTimeout(this.minuterie);
  }

  /** Redémarre l'application sur la nouvelle version. */
  installer(): void {
    void this.pont?.installUpdate();
  }
}
