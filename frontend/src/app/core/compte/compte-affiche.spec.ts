import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { CompteAffiche } from './compte-affiche';
import { joueurDemande } from './joueur-demande';

describe('CompteAffiche', () => {
  function ouvrir(): CompteAffiche {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({ providers: [provideHttpClient(withInterceptors([joueurDemande])), provideHttpClientTesting()] });
    return TestBed.inject(CompteAffiche);
  }

  function demander(url: string) {
    TestBed.inject(HttpClient).get(url).subscribe();
    return TestBed.inject(HttpTestingController).expectOne(url).request.headers;
  }

  beforeEach(() => localStorage.clear());
  afterEach(() => localStorage.clear());

  it("retient le joueur d'un lancement à l'autre", () => {
    expect(ouvrir().joueur()).toBeNull();
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });

    expect(ouvrir().joueur()).toEqual({ riotId: 'Zephyr#EUW', region: 'EUW' });
  });

  it.each(['pas du JSON', '{"riotId":3}', '"texte"'])('ignore un stockage abîmé : %s', (contenu) => {
    localStorage.setItem('recallstats.compte', contenu);

    expect(ouvrir().joueur()).toBeNull();
  });

  it("annonce le joueur à l'API, encodé", () => {
    ouvrir().choisir({ riotId: 'Æther Nø#EUW', region: 'EUW' });

    const entetes = demander('/api/player-stats');

    expect(entetes.get('X-Player-Riot-Id')).toBe('%C3%86ther%20N%C3%B8%23EUW');
    expect(entetes.get('X-Player-Region')).toBe('EUW');
  });

  it("n'annonce rien sans joueur, ni à un autre site", () => {
    ouvrir();
    expect(demander('/api/player-stats').has('X-Player-Riot-Id')).toBe(false);

    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });

    expect(demander('https://exemple.test/image.png').has('X-Player-Riot-Id')).toBe(false);
  });
});
