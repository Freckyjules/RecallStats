import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RankPoint } from '../../models/rank-history';
import { CourbeRang } from './courbe-rang';

function point(lp: number, score: number, changement: number | null, victoire: boolean): RankPoint {
  return {
    recordedAt: '2026-12-01T12:00:00Z',
    date: '2026-12-01',
    rankLabel: 'Or II',
    leaguePoints: lp,
    score,
    leaguePointsChange: changement,
    win: victoire,
    championName: 'Ahri',
  };
}

describe('CourbeRang', () => {
  let fixture: ComponentFixture<CourbeRang>;
  const element = () => fixture.nativeElement as HTMLElement;

  beforeEach(async () => {
    fixture = TestBed.createComponent(CourbeRang);
    fixture.componentRef.setInput('points', [point(45, 1445, null, true), point(63, 1463, 18, true), point(47, 1447, -16, false)]);
    fixture.componentRef.setInput('axe', [{ label: 'Or II', score: 1400 }]);
    await fixture.whenStable();
  });

  it('trace un point par relevé et les divisions sur l\'axe', () => {
    expect(element().querySelectorAll('circle.point').length).toBe(3);
    expect(element().querySelector('svg')?.textContent).toContain('Or II');
  });

  it('place un point plus haut quand le rang est meilleur', () => {
    const [premier, second] = [...element().querySelectorAll('circle.point')].map((c) => Number(c.getAttribute('cy')));

    expect(second).toBeLessThan(premier);
  });

  it('affiche le détail du point choisi au clavier', async () => {
    const svg = element().querySelector('svg')!;
    svg.dispatchEvent(new FocusEvent('focus'));
    svg.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    await fixture.whenStable();

    const infobulle = element().querySelector('.infobulle')?.textContent ?? '';
    expect(infobulle).toContain('01/12/2026');
    expect(infobulle).toContain('Or II 63 LP');
    expect(infobulle).toContain('+18 LP');
    expect(infobulle).toContain('Victoire');
    expect(infobulle).toContain('Ahri');
  });
});
