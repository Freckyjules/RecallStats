import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PlayerStats, PlayerStatsQuery } from '../models/player-stats';
import { paramsPeriode } from './periode-params';

/** Appels HTTP des statistiques du compte suivi. */
@Injectable({ providedIn: 'root' })
export class Statistiques {
  private readonly http = inject(HttpClient);

  /** Met à jour les statistiques chez Riot puis les renvoie ; les dernières connues si Riot ne répond pas. */
  lire(demande: PlayerStatsQuery): Observable<PlayerStats> {
    return this.http.get<PlayerStats>('/api/player-stats', { params: paramsPeriode(demande) });
  }
}
