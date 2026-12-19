import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ImportedRank } from '../../../core/partie/jeu-local';
import { RankImportResult } from '../models/rank-import';

/** Appel HTTP de l'import d'un historique de rang. */
@Injectable({ providedIn: 'root' })
export class ImportRangApi {
  private readonly http = inject(HttpClient);

  /** Ajoute à l'historique du joueur affiché les rangs lus sur LeagueOfGraphs. */
  importer(points: ImportedRank[]): Observable<RankImportResult> {
    return this.http.post<RankImportResult>('/api/rank-history/import', { points });
  }
}
