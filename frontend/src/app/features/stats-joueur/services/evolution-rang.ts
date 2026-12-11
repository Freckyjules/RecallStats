import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RankHistory, RankHistoryQuery } from '../models/rank-history';

/** Appels HTTP de l'évolution du rang. */
@Injectable({ providedIn: 'root' })
export class EvolutionRangApi {
  private readonly http = inject(HttpClient);

  /** Courbe tirée des relevés de l'application ; n'interroge pas Riot. */
  lire(demande: RankHistoryQuery): Observable<RankHistory> {
    let params = new HttpParams().set('queue', demande.queue).set('view', demande.view).set('period', demande.period);
    if (demande.period === 'Custom') {
      params = params.set('from', demande.from ?? '').set('to', demande.to ?? '');
    }
    return this.http.get<RankHistory>('/api/rank-history', { params });
  }
}
