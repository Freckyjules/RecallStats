import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Champion, LiveMatchup } from '../../../core/partie/live-game';
import { MatchupRef } from '../models/note';

/** Appels HTTP des matchups hors partie. */
@Injectable({ providedIn: 'root' })
export class MatchupsApi {
  private readonly http = inject(HttpClient);

  /** Décrit un matchup, avec l'historique du compte suivi. */
  lire(matchup: MatchupRef): Observable<LiveMatchup> {
    return this.http.get<LiveMatchup>('/api/matchups', { params: { ...matchup } });
  }

  /** Champions dont le nom contient le texte, sans souci de casse ni d'accents. */
  chercher(texte: string): Observable<Champion[]> {
    return this.http.get<Champion[]>('/api/matchups/champions', { params: { search: texte } });
  }
}
