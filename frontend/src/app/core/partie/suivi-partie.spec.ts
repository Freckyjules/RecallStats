import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { ObservedGame, PontPc } from './jeu-local';
import { LiveGame } from './live-game';
import { DELAI_REGARD_MS, SuiviPartie } from './suivi-partie';

const ATTENTE: LiveGame = { status: 'Waiting', champion: null, matchup: null, enemies: [], needsRole: false, recentNotes: [], notesCount: 0, otherRiotId: null, notePrompt: null };
const EN_JEU: LiveGame = { ...ATTENTE, status: 'InGame', champion: { id: 'Ahri', name: 'Ahri', imageUrl: '' } };

describe('SuiviPartie', () => {
  let http: HttpTestingController;
  let suivi: SuiviPartie;
  let naviguer: ReturnType<typeof vi.spyOn>;

  const regarder = (partie: LiveGame) => http.expectOne('/api/live-game').flush(partie);

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    naviguer = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    suivi = TestBed.inject(SuiviPartie);
    suivi.demarrer();
  });

  afterEach(() => {
    suivi.arreter();
    vi.useRealTimers();
  });

  it('bascule sur la partie en cours à son lancement, une seule fois', () => {
    regarder(ATTENTE);
    expect(naviguer).not.toHaveBeenCalled();

    vi.advanceTimersByTime(DELAI_REGARD_MS);
    regarder(EN_JEU);
    vi.advanceTimersByTime(DELAI_REGARD_MS);
    regarder(EN_JEU);

    expect(naviguer).toHaveBeenCalledTimes(1);
    expect(naviguer).toHaveBeenCalledWith('/partie-en-cours');
  });

  it('revient aux statistiques à la fin de la partie', () => {
    regarder(EN_JEU);
    vi.advanceTimersByTime(DELAI_REGARD_MS);

    regarder(ATTENTE);

    expect(naviguer).toHaveBeenLastCalledWith('/');
  });

  it('ouvre le débrief dès que Riot publie la partie terminée, une seule fois', () => {
    const ouvrir = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    const champion = { id: 'Mordekaiser', name: 'Mordekaiser', imageUrl: '' };
    const jeu = { matchId: 'EUW1_1', date: '2026-12-17', queueLabel: 'Solo/Duo', champion, opponent: { ...champion, id: 'Teemo', name: 'Teemo' }, role: 'Top' as const, roleLabel: 'Top', win: true };
    const fin: LiveGame = { ...ATTENTE, notePrompt: { champion, gameStartedAt: '2026-12-17T12:00:00Z', game: jeu } };

    regarder(fin);
    vi.advanceTimersByTime(DELAI_REGARD_MS);
    regarder(fin);

    expect(ouvrir).toHaveBeenCalledTimes(1);
    expect(ouvrir).toHaveBeenCalledWith(['/debrief', 'EUW1_1']);
    expect(suivi.debriefEnAttente()).toBe('EUW1_1');
  });
});

describe("SuiviPartie dans l'application PC", () => {
  const PARTIE: ObservedGame = { gameMode: 'CLASSIC', gameTimeSeconds: 30, activeRiotId: 'Zephyr#EUW', players: [] };
  let http: HttpTestingController;
  let suivi: SuiviPartie;

  function ouvrir(readGame: () => Promise<ObservedGame | null>): void {
    const pont: Partial<PontPc> = { readGame };
    window.recallStats = pont as PontPc;
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    suivi = TestBed.inject(SuiviPartie);
    suivi.demarrer();
  }

  afterEach(() => {
    suivi.arreter();
    delete window.recallStats;
  });

  it("envoie à l'API la partie lue dans le jeu", async () => {
    ouvrir(() => Promise.resolve(PARTIE));
    const envoi = await vi.waitFor(() => http.expectOne({ method: 'POST', url: '/api/live-game/observation' }));

    expect(envoi.request.body).toEqual(PARTIE);
    envoi.flush(EN_JEU);

    expect(suivi.enJeu()).toBe(true);
  });

  it.each([
    ['sans partie', () => Promise.resolve(null)],
    ["quand le jeu n'a pas pu être lu", () => Promise.reject(new Error('pont fermé'))],
  ])('demande seulement la situation %s', async (_cas, readGame) => {
    ouvrir(readGame);

    await vi.waitFor(() => http.expectOne({ method: 'GET', url: '/api/live-game' }));
    http.expectNone('/api/live-game/observation');
  });
});
