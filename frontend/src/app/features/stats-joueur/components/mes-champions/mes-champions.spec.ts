import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ChampionStats, ChampionStatsRow } from '../../models/champion-stats';
import { MesChampions } from './mes-champions';

function ligne(name: string, games: number, wins: number): ChampionStatsRow {
  return { champion: { id: name, name, imageUrl: `${name}.png` }, games, wins, losses: games - wins, winRate: Math.round((wins / games) * 1000) / 10 };
}

function stats(nombre: number): ChampionStats {
  return { queue: 'SoloDuo', period: 'Season', champions: Array.from({ length: nombre }, (_, i) => ligne(`Champion${i + 1}`, 20 - i, 10)) };
}

describe('MesChampions', () => {
  let fixture: ComponentFixture<MesChampions>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const requete = (): TestRequest => http.expectOne((r) => r.url === '/api/champion-stats');
  const lignes = () => [...element().querySelectorAll('tbody tr')];
  const bouton = (texte: string) => [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === texte);

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [MesChampions], providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MesChampions);
    fixture.componentRef.setInput('periode', { period: 'Season' });
    fixture.componentRef.setInput('version', 0);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('affiche parties, victoires / défaites et pourcentage, en Solo/Duo par défaut', async () => {
    const r = requete();
    expect(r.request.params.get('queue')).toBe('SoloDuo');
    r.flush({ queue: 'SoloDuo', period: 'Season', champions: [ligne('Mordekaiser', 214, 116), ligne('Sett', 3, 2)] });
    await fixture.whenStable();

    const [morde, sett] = lignes().map((l) => [...l.querySelectorAll('th, td')].map((c) => c.textContent?.trim().replace(/\s+/g, ' ')));
    expect(morde).toEqual(['Mordekaiser', '214', '116 / 98', '54,2 %']);
    expect(sett).toEqual(['Sett', '3', '2 / 1', '66,7 %']);
  });

  it('affiche 5 champions puis 5 de plus à chaque « Voir plus », jusqu\'au dernier', async () => {
    requete().flush(stats(12));
    await fixture.whenStable();
    expect(lignes().length).toBe(5);

    bouton('Voir plus')!.click();
    await fixture.whenStable();
    expect(lignes().length).toBe(10);

    bouton('Voir plus')!.click();
    await fixture.whenStable();
    expect(lignes().length).toBe(12);
    expect(bouton('Voir plus')).toBeUndefined();
  });

  it('demande tous les types de partie avec « Toutes » et repart de 5 champions', async () => {
    requete().flush(stats(12));
    await fixture.whenStable();
    bouton('Voir plus')!.click();
    await fixture.whenStable();

    bouton('Toutes')!.click();
    await fixture.whenStable();
    const r = requete();
    expect(r.request.params.has('queue')).toBe(false);
    r.flush(stats(12));
    await fixture.whenStable();

    expect(lignes().length).toBe(5);
  });

  it('indique qu\'aucune partie n\'a été jouée sur la période', async () => {
    requete().flush(stats(0));
    await fixture.whenStable();

    expect(element().textContent).toContain('Aucune partie sur cette période');
    expect(element().querySelector('table')).toBeNull();
  });
});
