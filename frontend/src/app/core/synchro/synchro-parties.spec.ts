import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { DELAI_PAQUET_MS, SynchroParties } from './synchro-parties';

describe('SynchroParties', () => {
  let http: HttpTestingController;
  let synchro: SynchroParties;

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    synchro = TestBed.inject(SynchroParties);
  });

  afterEach(() => {
    synchro.arreter();
    vi.useRealTimers();
  });

  it("annonce l'avancement et demande le paquet suivant après le délai", () => {
    synchro.demarrer();
    http.expectOne('/api/match-sync').flush({ total: 781, pending: 461 });

    expect(synchro.texte()).toBe('Lecture des parties de la saison : 320 / 781');
    http.expectNone('/api/match-sync');
    vi.advanceTimersByTime(DELAI_PAQUET_MS);
    http.expectOne('/api/match-sync').flush({ total: 781, pending: 0 });

    expect(synchro.texte()).toBe('');
    expect(synchro.version()).toBe(2);
  });

  it('ne recharge pas les écrans quand rien n\'a changé', () => {
    synchro.demarrer();
    http.expectOne('/api/match-sync').flush({ total: 5, pending: 0 });
    synchro.demarrer();
    http.expectOne('/api/match-sync').flush({ total: 5, pending: 0 });

    expect(synchro.version()).toBe(1);
  });
});
