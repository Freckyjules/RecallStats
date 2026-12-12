import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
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
});
