import { HttpClient } from '@angular/common/http';
import { Injectable, effect, inject, signal } from '@angular/core';
import { CompteAffiche } from './compte-affiche';

/** Icône et niveau du compte affiché, pour l'en-tête. */
export interface ProfilEnTete {
  /** Vide si Riot n'a pas répondu. */
  profileIconUrl: string;
  /** `null` si Riot n'a pas répondu. */
  summonerLevel: number | null;
}

/** Profil du compte affiché, relu à chaque changement de compte (`GET /api/tracked-account/profile`). */
@Injectable({ providedIn: 'root' })
export class ProfilCompte {
  private readonly http = inject(HttpClient);
  private readonly compte = inject(CompteAffiche);
  private readonly lu = signal<ProfilEnTete | null>(null);

  /** `null` tant qu'il n'est pas lu, ou si la lecture a échoué : l'en-tête montre alors l'initiale du joueur. */
  readonly profil = this.lu.asReadonly();

  constructor() {
    effect(() => {
      const joueur = this.compte.joueur();
      this.lu.set(null);
      if (joueur) {
        this.http.get<ProfilEnTete>('/api/tracked-account/profile').subscribe({ next: (profil) => this.lu.set(profil), error: () => undefined });
      }
    });
  }
}
