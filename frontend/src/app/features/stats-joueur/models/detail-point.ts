import { RankPoint } from './rank-history';

/** Date ISO (AAAA-MM-JJ) écrite à la française (JJ/MM/AAAA). */
export function dateFrancaise(date: string): string {
  const [annee, mois, jour] = date.split('-');
  return `${jour}/${mois}/${annee}`;
}

/** Rang et LP d'un point : « Or II 63 LP ». */
export function rangDuPoint(point: RankPoint): string {
  return `${point.rankLabel} ${point.leaguePoints} LP`;
}

/** Écart de LP avec le point précédent : « +18 LP », « -16 LP » ; vide pour le premier point. */
export function ecartDuPoint(point: RankPoint): string {
  const ecart = point.leaguePointsChange;
  if (ecart === null) {
    return '';
  }
  return ecart > 0 ? `+${ecart} LP` : `${ecart} LP`;
}

/** Résultat de la partie du point, écrit en toutes lettres ; vide s'il n'est pas connu. */
export function resultatDuPoint(point: RankPoint): string {
  if (point.win === null) {
    return '';
  }
  return point.win ? 'Victoire' : 'Défaite';
}
