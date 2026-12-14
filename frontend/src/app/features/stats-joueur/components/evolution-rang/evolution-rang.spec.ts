import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RankHistory, RankPoint } from '../../models/rank-history';
import { EvolutionRang } from './evolution-rang';

function point(lp: number, score: number): RankPoint {
  return { recordedAt: '2026-12-11T12:00:00Z', date: '2026-12-11', rankLabel: 'Or II', leaguePoints: lp, score, leaguePointsChange: null, win: null, championName: null };
}

function historique(points: RankPoint[]): RankHistory {
  return { queue: 'SoloDuo', view: 'PerGame', period: 'Season', historyStart: '2026-12-11', points, axis: [{ label: 'Or II', score: 1400 }] };
}

describe('EvolutionRang', () => {
  let fixture: ComponentFixture<EvolutionRang>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const requete = (): TestRequest => http.expectOne((r) => r.url === '/api/rank-history');

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [EvolutionRang],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(EvolutionRang);
    fixture.componentRef.setInput('periode', { period: 'Last30Days' });
    fixture.componentRef.setInput('version', 1);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('demande Solo/Duo par partie, sur la période des statistiques', () => {
    const params = requete().request.params;

    expect([params.get('queue'), params.get('view'), params.get('period')]).toEqual(['SoloDuo', 'PerGame', 'Last30Days']);
  });

  it('trace la courbe et indique le début de l\'historique', async () => {
    requete().flush(historique([point(45, 1445), point(63, 1463)]));
    await fixture.whenStable();

    expect(element().querySelector('app-courbe-rang')).not.toBeNull();
    expect(element().textContent).toContain('Historique enregistré depuis le 11/12/2026');
  });

  it('affiche le rang actuel et le record de la période', async () => {
    requete().flush(historique([point(45, 1445), { ...point(63, 1463), date: '2026-12-12' }, point(47, 1447)]));
    await fixture.whenStable();

    expect(element().querySelector('.rang')?.textContent).toBe('Or II 47 LP');
    expect(element().querySelector('.record')?.textContent).toContain('Or II 63 LP, le 12/12/2026');
    expect(element().querySelector('.resume image')?.getAttribute('href')).toContain('emblem-gold.png');
  });

  it('prévient quand il y a moins de deux points', async () => {
    requete().flush(historique([point(45, 1445)]));
    await fixture.whenStable();

    expect(element().querySelector('app-courbe-rang')).toBeNull();
    expect(element().textContent).toContain("Pas encore assez de parties pour tracer l'évolution");
  });

  it('recharge la courbe quand on choisit Flex', async () => {
    requete().flush(historique([]));
    await fixture.whenStable();

    [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === 'Flex')!.click();

    expect(requete().request.params.get('queue')).toBe('Flex');
  });
});
