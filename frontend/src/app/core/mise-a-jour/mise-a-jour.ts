import { Injectable, signal } from '@angular/core';
import { UpdateCheck } from '../partie/jeu-local';

/** L'application PC cherche elle-même les mises à jour : on lui demande seulement si une version est prête. */
export const DELAI_VERIFICATION_MS = 60_000;

/** Durée d'affichage du résultat d'une recherche. */
export const DUREE_RESULTAT_MS = 10_000;

/** Recherche demandée par l'utilisateur : en cours, ou son résultat. */
export type Recherche = { status: 'checking' } | UpdateCheck;

/** Mise à jour de l'application PC ; sans effet dans un navigateur. */
@Injectable({ providedIn: 'root' })
export class MiseAJour {
  private readonly pont = window.recallStats;
  private minuterie: ReturnType<typeof setTimeout> | undefined;
  private effacement: ReturnType<typeof setTimeout> | undefined;

  /** La page est affichée par l'application PC, la seule à se mettre à jour. */
  readonly disponible = this.pont !== undefined;

  /** Version prête à installer ; `null` s'il n'y en a pas, ou pendant une partie. */
  readonly version = signal<string | null>(null);

  /** Recherche demandée avec le bouton ; `null` s'il n'y a rien à en dire. */
  readonly recherche = signal<Recherche | null>(null);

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
    clearTimeout(this.effacement);
  }

  /** Cherche une mise à jour tout de suite et suit son téléchargement ; le résultat s'efface après quelques secondes. */
  async chercher(): Promise<void> {
    const enCours = this.recherche()?.status;
    if (!this.pont || enCours === 'checking' || enCours === 'downloading') {
      return;
    }
    clearTimeout(this.effacement);
    this.recherche.set({ status: 'checking' });

    try {
      let resultat = await this.pont.checkUpdate();
      if (resultat.status === 'downloading') {
        this.recherche.set(resultat);
        resultat = await this.pont.finishUpdateDownload();
      }
      this.recherche.set(resultat);
    } catch {
      this.recherche.set({ status: 'failed' });
    }

    this.effacement = setTimeout(() => this.recherche.set(null), DUREE_RESULTAT_MS);
    // Le bandeau qui propose de redémarrer s'affiche sans attendre la prochaine vérification.
    await this.demarrer();
  }

  /** Redémarre l'application sur la nouvelle version. */
  installer(): void {
    void this.pont?.installUpdate();
  }
}
