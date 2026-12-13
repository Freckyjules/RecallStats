import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { DELAI_RECHERCHE_MS, MatchupCherche, ObjetsMeilleursJoueurs, TopPlayerItems } from './objets-meilleurs-joueurs';

const URL = '/api/top-player-items/search';
const AHRI_ZED: MatchupCherche = { championId: 'Ahri', opponentId: 'Zed', role: 'Mid' };
const resultat = (games: number, reste: Partial<TopPlayerItems> = {}): TopPlayerItems => ({
  items: { games, builds: [], fourth: [], fifth: [], boots: [] },
  isSearching: true,
  isPaused: false,
  playersTotal: 22000,
  playersPending: 0,
  ...reste,
});

describe('ObjetsMeilleursJoueurs', () => {
  let http: HttpTestingController;
  const creer = () => TestBed.inject(ObjetsMeilleursJoueurs);

  beforeEach(() => {
    vi.useFakeTimers();
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    creer().suivre(null);
    http.verify();
    vi.useRealTimers();
    localStorage.clear();
  });

  it('montre mes objets par défaut, sans rien chercher', () => {
    const service = creer();

    service.suivre(AHRI_ZED);

    expect(service.affiche()).toBeNull();
  });

  it('retrouve le choix au lancement suivant', () => {
    localStorage.setItem('recallstats.objets', 'meilleurs-joueurs');

    expect(creer().affiche()).not.toBeNull();
  });

  it('compte les parties au fil de la recherche', () => {
    const service = creer();
    service.suivre(AHRI_ZED);
    service.choisir(true);
    expect(service.affiche()?.compteur).toBe('Recherche en cours');

    const envoi = http.expectOne(URL);
    expect(envoi.request.body).toEqual(AHRI_ZED);
    envoi.flush(resultat(1));
    expect(service.affiche()?.compteur).toBe('1 partie trouvée, recherche en cours');

    vi.advanceTimersByTime(DELAI_RECHERCHE_MS);
    http.expectOne(URL).flush(resultat(12, { isSearching: false }));
    expect(service.affiche()?.compteur).toBe('12 parties trouvées');
  });

  it('repart de zéro quand le matchup change, pas quand il est seulement rechargé', () => {
    const service = creer();
    service.choisir(true);
    service.suivre(AHRI_ZED);
    http.expectOne(URL).flush(resultat(5));

    service.suivre({ ...AHRI_ZED });
    expect(service.affiche()?.objets.games).toBe(5);

    service.suivre({ ...AHRI_ZED, opponentId: 'Garen' });
    expect(service.affiche()?.objets.games).toBe(0);
    http.expectOne(URL).flush(resultat(2));
  });

  it('garde les parties trouvées pendant une panne, et le dit', () => {
    const service = creer();
    service.choisir(true);
    service.suivre(AHRI_ZED);
    http.expectOne(URL).flush(resultat(5, { isPaused: true }));

    expect(service.affiche()?.objets.games).toBe(5);
    expect(service.affiche()?.compteur).toBe('Recherche en pause, le service Riot ne répond pas');
  });

  it('dit où en est le recensement des spécialistes', () => {
    const service = creer();
    service.choisir(true);
    service.suivre(AHRI_ZED);
    http.expectOne(URL).flush(resultat(0, { playersPending: 18800 }));

    expect(service.affiche()?.avancement.replace(/\s/g, ' ')).toBe('Recensement des spécialistes : 3 200 / 22 000 joueurs');
  });
});
