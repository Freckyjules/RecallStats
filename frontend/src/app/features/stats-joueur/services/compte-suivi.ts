import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Region, TrackAccountRequest, TrackedAccount } from '../models/tracked-account';

/** Appels HTTP du compte suivi. */
@Injectable({ providedIn: 'root' })
export class CompteSuivi {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/tracked-account';

  /** Compte suivi ; erreur `TrackedAccount.NoneTracked` (404) si aucun compte n'est déclaré. */
  lire(): Observable<TrackedAccount> {
    return this.http.get<TrackedAccount>(this.url);
  }

  /** Joueurs suivis : tous les comptes déjà déclarés, compte affiché compris. */
  tous(): Observable<TrackedAccount[]> {
    return this.http.get<TrackedAccount[]>(`${this.url}/all`);
  }

  /** Déclare le compte suivi ; le compte précédent reste en place si la demande est refusée. */
  declarer(demande: TrackAccountRequest): Observable<TrackedAccount> {
    return this.http.put<TrackedAccount>(this.url, demande);
  }

  /** Serveurs proposés, le serveur présélectionné marqué `isDefault`. */
  serveurs(): Observable<Region[]> {
    return this.http.get<Region[]>(`${this.url}/regions`);
  }
}
