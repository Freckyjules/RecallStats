import { dateFrancaise } from '../../../shared/format/format';
import { ecartDuPoint, rangDuPoint, resultatDuPoint } from './detail-point';
import { RankPoint } from './rank-history';

const POINT: RankPoint = {
  recordedAt: '2026-12-01T12:40:00Z',
  date: '2026-12-01',
  rankLabel: 'Or II',
  leaguePoints: 63,
  score: 1463,
  leaguePointsChange: 18,
  win: true,
  championName: 'Ahri',
  played: true,
};

describe('détail d\'un point', () => {
  it('écrit la date, le rang, l\'écart et le résultat comme au survol', () => {
    expect([dateFrancaise(POINT.date), rangDuPoint(POINT), ecartDuPoint(POINT), resultatDuPoint(POINT)]).toEqual([
      '01/12/2026',
      'Or II 63 LP',
      '+18 LP',
      'Victoire',
    ]);
  });

  it('écrit une perte avec son signe et laisse vide ce qui est inconnu', () => {
    const point = { ...POINT, leaguePointsChange: -16, win: null };

    expect([ecartDuPoint(point), resultatDuPoint(point)]).toEqual(['-16 LP', '']);
    expect(ecartDuPoint({ ...POINT, leaguePointsChange: null })).toBe('');
  });
});
