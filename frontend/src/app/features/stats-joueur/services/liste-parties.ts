import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ListeParties } from '../models/partie';
import { FiltreParties } from '../models/role-stats';

/** Appel HTTP de la liste des parties. */
@Injectable({ providedIn: 'root' })
export class ListePartiesApi {
  private readonly http = inject(HttpClient);

  /** Donne les dernières parties, de la plus récente à la plus ancienne. */
  lire(type: FiltreParties, nombre: number): Observable<ListeParties> {
    const params = new HttpParams().set('count', nombre);
    return this.http.get<ListeParties>('/api/games', { params: type ? params.set('queue', type) : params });
  }
}
