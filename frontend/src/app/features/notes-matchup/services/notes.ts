import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { MatchupNote, MatchupRef, RecentGame } from '../models/note';

/** Appels HTTP des notes de matchup. */
@Injectable({ providedIn: 'root' })
export class NotesApi {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/matchup-notes';

  /** Notes d'un matchup, de la plus récente à la plus ancienne. */
  lister(matchup: MatchupRef): Observable<MatchupNote[]> {
    return this.http.get<MatchupNote[]>(this.url, { params: { ...matchup } });
  }

  /** Dernières parties du compte suivi, avec leur note. */
  dernieresParties(): Observable<RecentGame[]> {
    return this.http.get<RecentGame[]>(`${this.url}/recent-games`);
  }

  /** Écrit la note d'une partie, sur l'adversaire affiché. */
  ecrire(partie: RecentGame, text: string): Observable<MatchupNote> {
    return this.http.post<MatchupNote>(this.url, { matchId: partie.matchId, opponentId: partie.opponent.id, text });
  }

  /** Écrit une note libre, datée du jour. */
  ecrireLibre(matchup: MatchupRef, text: string): Observable<MatchupNote> {
    return this.http.post<MatchupNote>(`${this.url}/free`, { ...matchup, text });
  }

  /** Remplace le texte d'une note. */
  modifier(id: number, text: string): Observable<MatchupNote> {
    return this.http.put<MatchupNote>(`${this.url}/${id}`, { text });
  }

  /** Supprime une note ; sans confirmation, l'API répond par la question à poser. */
  supprimer(id: number, confirme: boolean): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`, { params: { confirmed: confirme } });
  }
}
