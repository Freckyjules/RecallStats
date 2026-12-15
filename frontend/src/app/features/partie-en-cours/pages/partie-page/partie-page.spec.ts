import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { LiveGame } from '../../../../core/partie/live-game';
import { ObjetsMeilleursJoueurs } from '../../../../core/objets/objets-meilleurs-joueurs';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { PartiePage } from './partie-page';

const ATTENTE: LiveGame = { status: 'Waiting', champion: null, matchup: null, enemies: [], needsRole: false, recentNotes: [], notesCount: 0, otherRiotId: null, notePrompt: null };

describe('PartiePage', () => {
  let fixture: ComponentFixture<PartiePage>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;

  async function afficher(partie: LiveGame): Promise<void> {
    TestBed.inject(SuiviPartie).remplacer(partie);
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [PartiePage], providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(PartiePage);
  });

  afterEach(() => {
    TestBed.inject(SuiviPartie).arreter();
    TestBed.inject(SynchroParties).arreter();
    TestBed.inject(ObjetsMeilleursJoueurs).suivre(null);
    localStorage.clear();
  });

  it.each([
    [ATTENTE, "En attente d'une partie"],
    [{ ...ATTENTE, status: 'UnsupportedMode' } as LiveGame, 'Mode non pris en charge'],
    [{ ...ATTENTE, status: 'InGame', champion: { id: 'Ahri', name: 'Ahri', imageUrl: '' } } as LiveGame, 'Ahri'],
  ])('affiche la situation %#', async (partie, attendu) => {
    await afficher(partie);

    expect(element().querySelector('h1')?.textContent).toContain(attendu);
  });

  it("explique dans un navigateur que la détection demande l'application PC", async () => {
    await afficher(ATTENTE);

    expect(element().textContent).toContain("Gardez l'application RecallStats ouverte");
  });

  it("affiche le matchup et permet de corriger l'adversaire", async () => {
    const ahri = { id: 'Ahri', name: 'Ahri', imageUrl: '' };
    const zed = { id: 'Zed', name: 'Zed', imageUrl: '' };
    const garen = { id: 'Garen', name: 'Garen', imageUrl: '' };
    const matchup = { champion: ahri, opponent: zed, role: 'Mid' as const, roleLabel: 'Mid', games: 5, wins: 3, winRate: 60 };
    const partie: LiveGame = { ...ATTENTE, status: 'InGame', champion: ahri, matchup, enemies: [zed, garen] };
    await afficher(partie);
    expect(element().textContent).toContain('Ahri vs Zed');
    expect(element().textContent).toContain('Mon historique : 5 parties, 60,0 %');

    const bouton = (texte: string) => [...element().querySelectorAll('button')].find((b) => b.textContent?.includes(texte))!;
    bouton("Changer d'adversaire").click();
    await fixture.whenStable();
    bouton('Garen').click();
    const envoi = http.expectOne({ method: 'PUT', url: '/api/live-game/opponent' });
    expect(envoi.request.body).toEqual({ championId: 'Garen', role: null });
    envoi.flush({ ...partie, matchup: { ...matchup, opponent: garen, games: 0 } });
    await fixture.whenStable();

    expect(element().textContent).toContain('Ahri vs Garen');
    expect(element().textContent).toContain('Premier matchup contre Garen');
  });

  it('cherche les objets des meilleurs joueurs sur le matchup de la partie, une seule fois par matchup', async () => {
    const champion = (id: string) => ({ id, name: id, imageUrl: '' });
    const items = { games: 0, builds: [], fourth: [], fifth: [], boots: [] };
    const matchup = { champion: champion('Ahri'), opponent: champion('Zed'), role: 'Mid' as const, roleLabel: 'Mid', games: 0, wins: 0, winRate: 0, items };
    const partie: LiveGame = { ...ATTENTE, status: 'InGame', champion: champion('Ahri'), matchup, enemies: [champion('Zed')] };
    await afficher(partie);

    [...element().querySelectorAll('button')].find((b) => b.textContent?.includes('Spécialistes'))!.click();
    const envoi = http.expectOne('/api/top-player-items/search?source=Specialists');
    expect(envoi.request.body).toEqual({ championId: 'Ahri', opponentId: 'Zed', role: 'Mid' });
    envoi.flush({ items: { ...items, games: 5 }, isSearching: true, isPaused: false, playersTotal: 1, playersPending: 0 });
    await afficher({ ...partie, matchup: { ...matchup } });

    expect(element().textContent).toContain('5 parties trouvées, recherche en cours');
    http.expectNone('/api/top-player-items/search?source=Specialists');
  });

  it('demande mon rôle quand le jeu ne le donne pas', async () => {
    const zed = { id: 'Zed', name: 'Zed', imageUrl: '' };
    await afficher({ ...ATTENTE, status: 'InGame', champion: { id: 'Ahri', name: 'Ahri', imageUrl: '' }, enemies: [zed], needsRole: true });
    const bouton = (texte: string) => [...element().querySelectorAll('button')].find((b) => b.textContent?.includes(texte))!;
    expect(bouton('Zed').disabled).toBe(true);

    bouton('Mid').click();
    await fixture.whenStable();
    bouton('Zed').click();

    expect(http.expectOne('/api/live-game/opponent').request.body).toEqual({ championId: 'Zed', role: 'Mid' });
  });

  it('suit le compte qui joue sur le serveur du compte suivi', async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    await afficher({ ...ATTENTE, status: 'OtherAccount', otherRiotId: 'Nova#EUW' });
    expect(element().textContent).toContain('Cette partie est jouée avec un autre compte que le compte suivi');

    element().querySelector('button')!.click();
    const envoi = http.expectOne({ method: 'PUT', url: '/api/tracked-account' });

    expect(envoi.request.body).toEqual({ riotId: 'Nova#EUW', region: 'EUW' });
    envoi.flush({ riotId: 'Nova#EUW', region: 'EUW' });
    http.expectOne('/api/live-game');
    expect(TestBed.inject(CompteAffiche).joueur()?.riotId).toBe('Nova#EUW');
  });
});
