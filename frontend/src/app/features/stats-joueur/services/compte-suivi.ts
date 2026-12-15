import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { AccountProfile } from '../models/account-profile';
import { Region, TrackAccountRequest, TrackedAccount } from '../models/tracked-account';

/** Appels HTTP du compte suivi. */
@Injectable({ providedIn: 'root' })
export class CompteSuivi {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/tracked-account';

  /** Compte affiché sur cet appareil ; erreur `TrackedAccount.NoneTracked` (404) si l'API ne le suit pas. */
  lire(): Observable<TrackedAccount> {
    return this.http.get<TrackedAccount>(this.url);
  }

  /** Profil de la carte du compte affiché : icône, niveau, bandeau et historique gardé par l'application. */
  profil(): Observable<AccountProfile> {
    return this.http.get<AccountProfile>(`${this.url}/profile`);
  }

  /** Joueurs suivis : tous les comptes déjà déclarés, communs à tous les appareils. */
  tous(): Observable<TrackedAccount[]> {
    return this.http.get<TrackedAccount[]>(`${this.url}/all`);
  }

  /** Vérifie un compte chez Riot et l'ajoute aux joueurs suivis. */
  declarer(demande: TrackAccountRequest): Observable<TrackedAccount> {
    return this.http.put<TrackedAccount>(this.url, demande);
  }

  /** Serveurs proposés, le serveur présélectionné marqué `isDefault`. */
  serveurs(): Observable<Region[]> {
    return this.http.get<Region[]>(`${this.url}/regions`);
  }
}
