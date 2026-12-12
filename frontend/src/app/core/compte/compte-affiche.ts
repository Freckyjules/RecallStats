import { Injectable, signal } from '@angular/core';

/** Joueur affiché sur cet appareil. */
export interface Joueur {
  riotId: string;
  region: string;
}

const CLE = 'recallstats.compte';

/** Compte affiché, choisi et retenu par cet appareil ; l'API sert le joueur qu'on lui demande (ADR 0014). */
@Injectable({ providedIn: 'root' })
export class CompteAffiche {
  private readonly choisi = signal<Joueur | null>(lireStockage());

  /** Joueur affiché ; `null` tant qu'aucun n'a été choisi sur cet appareil. */
  readonly joueur = this.choisi.asReadonly();

  /** Retient le joueur à afficher, d'un lancement à l'autre. */
  choisir({ riotId, region }: Joueur): void {
    this.choisi.set({ riotId, region });
    try {
      localStorage.setItem(CLE, JSON.stringify({ riotId, region }));
    } catch {
      // Stockage refusé par le navigateur : le choix vaut jusqu'à la fermeture.
    }
  }
}

function lireStockage(): Joueur | null {
  try {
    const joueur = JSON.parse(localStorage.getItem(CLE) ?? 'null') as Partial<Joueur> | null;
    return typeof joueur?.riotId === 'string' && typeof joueur.region === 'string' ? { riotId: joueur.riotId, region: joueur.region } : null;
  } catch {
    return null;
  }
}
