import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RankHistory, RankHistoryQuery } from '../models/rank-history';
import { paramsPeriode } from './periode-params';

/** Appels HTTP de l'évolution du rang. */
@Injectable({ providedIn: 'root' })
export class EvolutionRangApi {
  private readonly http = inject(HttpClient);

  /** Courbe tirée des relevés de l'application ; n'interroge pas Riot. */
  lire(demande: RankHistoryQuery): Observable<RankHistory> {
    const params = paramsPeriode(demande).set('queue', demande.queue).set('view', demande.view);
    return this.http.get<RankHistory>('/api/rank-history', { params });
  }
}
