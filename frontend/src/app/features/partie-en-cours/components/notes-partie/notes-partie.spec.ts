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
  const textes = () => [...element().querySelectorAll('app-note p')].map((p) => p.textContent);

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

  it('affiche les notes en lecture seule, sans bouton quand tout est affiché', async () => {
    await afficher('Zed', [note('Garder le flash')], 1);

    expect(element().textContent).toContain('11/12/2026 · Défaite');
    expect(element().querySelectorAll('button, textarea').length).toBe(0);
  });

  it("indique qu'il n'y a aucune note", async () => {
    await afficher('Zed', [], 0);

    expect(element().textContent).toContain('Aucune note sur ce matchup');
  });

  it('affiche toutes les notes à la demande, puis celles du nouvel adversaire', async () => {
    await afficher('Zed', [note('4'), note('3'), note('2')], 4);
    element().querySelector('button')!.click();
    http.expectOne((r) => r.url === '/api/matchup-notes' && r.params.get('opponentId') === 'Zed').flush([note('4'), note('3'), note('2'), note('1')]);
    await fixture.whenStable();
    expect(textes()).toEqual(['4', '3', '2', '1']);

    await afficher('Garen', [note('Esquiver son E')], 1);

    expect(textes()).toEqual(['Esquiver son E']);
  });
});
