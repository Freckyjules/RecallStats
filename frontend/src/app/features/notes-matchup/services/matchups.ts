import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Champion, LaneRole, LiveMatchup } from '../../../core/partie/live-game';
import { MatchupRef } from '../models/note';
import { MatchupOverview, MatchupSummary } from '../models/resume-matchup';

/** Appels HTTP des matchups hors partie. */
@Injectable({ providedIn: 'root' })
export class MatchupsApi {
  private readonly http = inject(HttpClient);

  /** Décrit un matchup, avec l'historique du compte suivi. */
  lire(matchup: MatchupRef): Observable<LiveMatchup> {
    return this.http.get<LiveMatchup>('/api/matchups', { params: { ...matchup } });
  }

  /** Matchups les plus joués (au plus `nombre`), difficiles et points forts. */
  vueEnsemble(nombre: number): Observable<MatchupOverview> {
    return this.http.get<MatchupOverview>('/api/matchups/overview', { params: { count: nombre } });
  }

  /** Champions du joueur déjà joués contre un adversaire, les meilleurs d'abord. */
  contre(opponentId: string, role: LaneRole): Observable<MatchupSummary[]> {
    return this.http.get<MatchupSummary[]>('/api/matchups/against', { params: { opponentId, role } });
  }

  /** Champions dont le nom contient le texte, sans souci de casse ni d'accents. */
  chercher(texte: string): Observable<Champion[]> {
    return this.http.get<Champion[]>('/api/matchups/champions', { params: { search: texte } });
  }
}
