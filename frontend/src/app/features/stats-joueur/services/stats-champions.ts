import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ChampionStats, ChampionStatsQuery } from '../models/champion-stats';
import { paramsPeriode } from './periode-params';

/** Appels HTTP des stats par champion. */
@Injectable({ providedIn: 'root' })
export class StatsChampionsApi {
  private readonly http = inject(HttpClient);

  /** Compte les parties déjà lues ; n'interroge pas Riot. */
  lire(demande: ChampionStatsQuery): Observable<ChampionStats> {
    const params = paramsPeriode(demande);
    return this.http.get<ChampionStats>('/api/champion-stats', { params: demande.queue ? params.set('queue', demande.queue) : params });
  }
}
