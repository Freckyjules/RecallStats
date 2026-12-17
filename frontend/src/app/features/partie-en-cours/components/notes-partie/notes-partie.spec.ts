import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { LiveMatchup, LiveNote } from '../../../../core/partie/live-game';
import { NotesPartie } from './notes-partie';

const champion = (id: string) => ({ id, name: id, imageUrl: '' });
const matchup = (adversaire: string): LiveMatchup => ({
  champion: champion('Ahri'),
  opponent: champion(adversaire),
  role: 'Mid',
  roleLabel: 'Mid',
  games: 0,
  wins: 0,
  winRate: 0,
});
const note = (text: string): LiveNote => ({ heading: '11/12/2026 · Défaite', win: false, text });

describe('NotesPartie', () => {
  let fixture: ComponentFixture<NotesPartie>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const textes = () => [...element().querySelectorAll('app-note p:not(.plaisir)')].map((p) => p.textContent);

  async function afficher(adversaire: string, recentes: LiveNote[], total: number): Promise<void> {
    fixture.componentRef.setInput('matchup', matchup(adversaire));
    fixture.componentRef.setInput('recentes', recentes);
    fixture.componentRef.setInput('total', total);
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [NotesPartie], providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(NotesPartie);
  });

  const repondre = (adversaire: string, notes: object[]) =>
    http.expectOne((r) => r.url === '/api/matchup-notes' && r.params.get('opponentId') === adversaire).flush(notes);

  afterEach(() => http.verify());

  it('affiche les notes en lecture seule, avec le score et le plaisir de jeu', async () => {
    await afficher('Zed', [note('Garder le flash')], 1);
    repondre('Zed', [{ ...note('Garder le flash'), score: '2 / 8 / 4', enjoyment: 3 }]);
    await fixture.whenStable();

    expect(element().querySelector('header')?.textContent?.replace(/\s+/g, ' ').trim()).toBe('11/12/2026 · Défaite · 2 / 8 / 4');
    expect(element().querySelector('.plaisir')?.textContent?.replace(/\s+/g, ' ').trim()).toBe('Plaisir de jeu 3 / 5');
    expect(element().querySelectorAll('button, textarea').length).toBe(0);
  });

  it("indique qu'il n'y a aucune note", async () => {
    await afficher('Zed', [], 0);
    repondre('Zed', []);
    await fixture.whenStable();

    expect(element().textContent).toContain('Aucune note sur ce matchup');
  });

  it('montre 5 notes, puis 5 de plus, puis celles du nouvel adversaire', async () => {
    const sept = ['7', '6', '5', '4', '3', '2', '1'].map(note);
    await afficher('Zed', sept.slice(0, 5), 7);
    repondre('Zed', sept);
    await fixture.whenStable();
    expect(textes()).toEqual(['7', '6', '5', '4', '3']);

    element().querySelector('button')!.click();
    await fixture.whenStable();
    expect(textes()).toEqual(['7', '6', '5', '4', '3', '2', '1']);
    expect(element().querySelector('button')).toBeNull();

    await afficher('Garen', [note('Esquiver son E')], 1);
    repondre('Garen', [note('Esquiver son E')]);
    await fixture.whenStable();

    expect(textes()).toEqual(['Esquiver son E']);
  });
});
