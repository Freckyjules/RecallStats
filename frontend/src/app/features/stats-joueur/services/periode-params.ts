import { HttpParams } from '@angular/common/http';
import { PlayerStatsQuery } from '../models/player-stats';

/** Paramètres HTTP d'une période ; les dates ne sont envoyées que pour une période entre deux dates. */
export function paramsPeriode(periode: PlayerStatsQuery): HttpParams {
  const params = new HttpParams().set('period', periode.period);
  return periode.period === 'Custom' ? params.set('from', periode.from ?? '').set('to', periode.to ?? '') : params;
}
