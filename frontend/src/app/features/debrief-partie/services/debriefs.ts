import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Debrief, SaveDebriefRequest } from '../models/debrief';

/** Appels HTTP du débrief de partie. */
@Injectable({ providedIn: 'root' })
export class Debriefs {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/debriefs';

  /** Débrief d'une partie : son résumé et les débriefs déjà faits sur le matchup. */
  lire(matchId: string): Observable<Debrief> {
    return this.http.get<Debrief>(`${this.url}/${encodeURIComponent(matchId)}`);
  }

  /** Enregistre le débrief ; le point clé devient une note du matchup. */
  enregistrer(demande: SaveDebriefRequest): Observable<void> {
    return this.http.post<void>(this.url, demande);
  }
}
