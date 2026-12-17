import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LiveMatchup } from '../../../../core/partie/live-game';
import { MatchupNote } from '../../models/note';
import { MatchupPage } from './matchup-page';

const champion = (id: string) => ({ id, name: id, imageUrl: '' });
const MATCHUP: LiveMatchup = { champion: champion('Ahri'), opponent: champion('Zed'), role: 'Mid', roleLabel: 'Mid', games: 5, wins: 3, winRate: 60 };
const NOTE: MatchupNote = { id: 1, heading: '12/12/2026 · Note libre', win: null, text: 'Jouer safe avant son niveau 6' };

describe('MatchupPage', () => {
  let fixture: ComponentFixture<MatchupPage>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const notes = () => http.expectOne((r) => r.method === 'GET' && r.url === '/api/matchup-notes');

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [MatchupPage], providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MatchupPage);
    fixture.componentRef.setInput('championId', 'Ahri');
    fixture.componentRef.setInput('opponentId', 'Zed');
    fixture.componentRef.setInput('role', 'Mid');
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it("affiche l'historique et ajoute une note libre", async () => {
    http.expectOne((r) => r.url === '/api/matchups' && r.params.get('role') === 'Mid').flush(MATCHUP);
    notes().flush([]);
    await fixture.whenStable();
    const chiffres = [...element().querySelectorAll('dd')].map((d) => d.textContent?.replace(/\s+/g, ''));
    expect(chiffres.slice(0, 2)).toEqual(['5parties', '60%3V·2D']);
    expect(element().textContent).toContain('Aucune note sur ce matchup');
    http.expectOne((r) => r.url === '/api/games' && r.params.get('opponentId') === 'Zed' && r.params.get('count') === '5').flush({ games: [], hasMore: false, hasMissingDetails: false });
    await fixture.whenStable();
    expect(element().textContent).toContain('Mes parties contre Zed');

    const zone = element().querySelector('textarea')!;
    zone.value = NOTE.text;
    zone.dispatchEvent(new Event('input'));
    element().querySelector('form')!.dispatchEvent(new Event('submit'));
    const envoi = http.expectOne({ method: 'POST', url: '/api/matchup-notes/free' });
    expect(envoi.request.body).toEqual({ championId: 'Ahri', opponentId: 'Zed', role: 'Mid', text: NOTE.text });
    envoi.flush(NOTE);
    notes().flush([NOTE]);
    await fixture.whenStable();

    expect(element().textContent).toContain('12/12/2026 · Note libre');
    expect(element().querySelector('textarea')!.value).toBe('');
  });

  it('montre 5 notes, avec le score et le plaisir de jeu, puis 5 de plus', async () => {
    http.expectOne((r) => r.url === '/api/matchups').flush(MATCHUP);
    const sept = [7, 6, 5, 4, 3, 2, 1].map((i) => ({ ...NOTE, id: i, text: `note ${i}`, score: '7 / 3 / 9', enjoyment: 4 }));
    notes().flush(sept);
    await fixture.whenStable();
    http.match((r) => r.url === '/api/games');

    const carte = element().querySelector('[aria-label="Notes et débriefs"]')!;
    expect(carte.textContent).toContain('7 notes');
    expect(carte.querySelectorAll('app-note').length).toBe(5);
    expect(carte.querySelector('app-note header')?.textContent).toContain('7 / 3 / 9');
    expect(carte.querySelector('.plaisir')?.textContent).toContain('4 / 5');

    [...carte.querySelectorAll('button')].find((b) => b.textContent?.includes('Voir 5 de plus'))!.click();
    await fixture.whenStable();

    expect(carte.querySelectorAll('app-note').length).toBe(7);
  });

  it('signale un matchup introuvable', async () => {
    http.expectOne((r) => r.url === '/api/matchups').flush({ code: 'Matchup.UnknownChampion' }, { status: 400, statusText: 'Bad Request' });
    notes().flush([]);
    await fixture.whenStable();

    expect(element().textContent).toContain('Matchup introuvable');
  });
});
