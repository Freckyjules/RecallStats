import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { LaneRole, LiveGame } from '../../../core/partie/live-game';

/** Appels HTTP du choix de l'adversaire. */
@Injectable({ providedIn: 'root' })
export class AdversaireApi {
  private readonly http = inject(HttpClient);

  /** Choisit ou corrige l'adversaire ; le rôle n'est utile que si le jeu ne le donne pas. */
  choisir(championId: string, role: LaneRole | null): Observable<LiveGame> {
    return this.http.put<LiveGame>('/api/live-game/opponent', { championId, role });
  }
}
