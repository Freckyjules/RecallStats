import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { MatchupOverview, MatchupSummary } from '../../models/resume-matchup';
import { PreparationPage } from './preparation-page';

const matchup = (adversaire: string, games: number, winRate: number, notesCount = 0): MatchupSummary => ({
  champion: { id: 'Mordekaiser', name: 'Mordekaiser', imageUrl: '' },
  opponent: { id: adversaire, name: adversaire, imageUrl: '' },
  role: 'Top',
  roleLabel: 'Top',
  games,
  wins: Math.round((games * winRate) / 100),
  winRate,
  notesCount,
});
const VUE: MatchupOverview = {
  mostPlayed: [matchup('Darius', 23, 52.2), matchup('Garen', 22, 68.2)],
  hasMore: true,
  difficult: [matchup('Aatrox', 8, 25), matchup('Shen', 8, 25, 2)],
  strengths: [matchup('Yorick', 7, 85.7)],
};

describe('PreparationPage', () => {
  let fixture: ComponentFixture<PreparationPage>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const carte = (nom: string) => element().querySelector(`section[aria-label="${nom}"]`)!;
  const vue = (nombre: string) => http.expectOne((r) => r.url === '/api/matchups/overview' && r.params.get('count') === nombre);

  async function ouvrir(): Promise<void> {
    fixture = TestBed.createComponent(PreparationPage);
    await fixture.whenStable();
  }

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ imports: [PreparationPage], providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => localStorage.clear());

  it('affiche les trois listes et signale les matchups difficiles sans note', async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    await ouvrir();
    vue('10').flush(VUE);
    await fixture.whenStable();

    const difficiles = [...carte('Matchups difficiles').querySelectorAll('a')];
    expect(difficiles[0].textContent).toContain('Mordekaiser vs Aatrox');
    expect(difficiles[0].textContent).toContain('Top · 8 parties · pas de note');
    expect(difficiles[1].textContent).toContain('2 notes');
    expect(carte('Tes points forts').textContent).toContain('85,7 %');
    expect(carte('Tes points forts').textContent).not.toContain('pas de note');
    const plusJoues = [...carte('Tes matchups les plus joués').querySelectorAll('a')];
    expect(plusJoues.map((a) => a.getAttribute('href'))).toEqual(['/matchup/Mordekaiser/Darius/Top', '/matchup/Mordekaiser/Garen/Top']);
  });

  it('propose le rôle du matchup le plus joué', async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    await ouvrir();
    vue('10').flush(VUE);
    await fixture.whenStable();

    expect(element().querySelector('app-filtres .actif')?.textContent?.trim()).toBe('Top');
  });

  it('charge dix matchups de plus avec « Voir plus »', async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    await ouvrir();
    vue('10').flush(VUE);
    await fixture.whenStable();

    element().querySelector<HTMLButtonElement>('.plus')!.click();
    await fixture.whenStable();
    vue('20').flush({ ...VUE, hasMore: false });
    await fixture.whenStable();

    expect(element().querySelector('.plus')).toBeNull();
  });

  it("prévient quand les matchups n'ont pas pu être chargés", async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    await ouvrir();
    vue('10').flush(null, { status: 503, statusText: 'Indisponible' });
    await fixture.whenStable();

    expect(element().querySelector('.message-erreur')?.textContent).toContain("Tes matchups n'ont pas pu être chargés.");
  });

  it('renvoie vers la page Statistiques tant que cet appareil n’a pas de compte', async () => {
    await ouvrir();

    expect(element().querySelector('a')?.getAttribute('href')).toBe('/');
    http.expectNone(() => true);
  });
});
