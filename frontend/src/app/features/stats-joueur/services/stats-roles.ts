import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { RoleStats, RoleStatsQuery } from '../models/role-stats';
import { paramsPeriode } from './periode-params';

/** Appels HTTP des stats par rôle. */
@Injectable({ providedIn: 'root' })
export class StatsRolesApi {
  private readonly http = inject(HttpClient);

  /** Compte les parties déjà lues ; n'interroge pas Riot. */
  lire(demande: RoleStatsQuery): Observable<RoleStats> {
    const params = paramsPeriode(demande);
    return this.http.get<RoleStats>('/api/role-stats', { params: demande.queue ? params.set('queue', demande.queue) : params });
  }
}
