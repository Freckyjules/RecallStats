import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RoleStats } from '../../models/role-stats';
import { StatsRoles } from './stats-roles';

const STATS: RoleStats = {
  queue: 'SoloDuo',
  period: 'Season',
  roles: [
    { role: 'Top', roleLabel: 'Top', games: 0, wins: 0, winRate: 0 },
    { role: 'Jungle', roleLabel: 'Jungle', games: 1, wins: 0, winRate: 0 },
    { role: 'Mid', roleLabel: 'Mid', games: 20, wins: 12, winRate: 60 },
    { role: 'Adc', roleLabel: 'ADC', games: 0, wins: 0, winRate: 0 },
    { role: 'Support', roleLabel: 'Support', games: 0, wins: 0, winRate: 0 },
  ],
};

describe('StatsRoles', () => {
  let fixture: ComponentFixture<StatsRoles>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const requete = (): TestRequest => http.expectOne((r) => r.url === '/api/role-stats');

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [StatsRoles], providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(StatsRoles);
    fixture.componentRef.setInput('periode', { period: 'Season' });
    fixture.componentRef.setInput('type', 'SoloDuo');
    fixture.componentRef.setInput('version', 0);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('affiche les cinq rôles de Top à Support, pour le type de partie demandé', async () => {
    const r = requete();
    expect(r.request.params.get('queue')).toBe('SoloDuo');
    r.flush(STATS);
    await fixture.whenStable();

    const lignes = [...element().querySelectorAll('tbody tr')].map((l) => l.textContent ?? '');
    expect([...element().querySelectorAll('tbody th')].map((r) => r.textContent?.trim())).toEqual(['Top', 'Jungle', 'Mid', 'ADC', 'Support']);
    expect(lignes[0]).toContain('0 partie');
    expect(lignes[0]).toContain('-- %');
    expect(element().querySelectorAll('.barre').length).toBe(5);
    expect(lignes[1]).toContain('1 partie');
    expect(lignes[2]).toContain('20 parties');
    expect(lignes[2]).toContain('60,0 %');
    expect(lignes[1]).toContain('0,0 %');
  });

  it('recharge les rôles quand le type de partie change, sans filtre pour toutes', async () => {
    requete().flush(STATS);
    await fixture.whenStable();

    fixture.componentRef.setInput('type', null);
    fixture.detectChanges();

    expect(requete().request.params.has('queue')).toBe(false);
  });
});
