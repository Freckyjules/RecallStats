import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ChampionJeu, ListePartiesDuMatchup, MatchupDesParties, PartieDuMatchup } from '../partie-matchup';
import { PartiesDuMatchup } from './parties-du-matchup';

const champion = (id: string): ChampionJeu => ({ id, name: id, imageUrl: '' });
const objet = (name: string) => ({ name, imageUrl: '' });
const AHRI_ZED: MatchupDesParties = { championId: 'Ahri', opponentId: 'Zed', role: 'Mid' };
const URL = '/api/games?championId=Ahri&opponentId=Zed&role=Mid';

function partie(id: string, reste: Partial<PartieDuMatchup> = {}): PartieDuMatchup {
  return {
    matchId: id,
    gameEndAt: new Date().toISOString(),
    queueLabel: 'Solo/Duo',
    win: true,
    isRemake: false,
    champion: champion('Ahri'),
    opponent: champion('Zed'),
    details: {
      kills: 8,
      deaths: 2,
      assists: 5,
      creepScore: 210,
      durationSeconds: 1694,
      items: [objet('Malfaisance')],
      // Mon équipe est la rouge : elle doit quand même passer en premier.
      blueTeam: ['Garen', 'Lee', 'Zed', 'Jinx', 'Leona'].map(champion),
      redTeam: ['Darius', 'Vi', 'Ahri', 'Kaisa', 'Nami'].map(champion),
      opponent: { kills: 3, deaths: 7, assists: 2, creepScore: 185, items: [objet('Sablier de Zhonya'), objet('Sandales de Mercure')] },
    },
    ...reste,
  };
}

const liste = (games: PartieDuMatchup[], hasMore = false): ListePartiesDuMatchup => ({ games, hasMore, hasMissingDetails: false });

describe('PartiesDuMatchup', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<PartiesDuMatchup>;
  const element = () => fixture.nativeElement as HTMLElement;

  async function afficher(matchup = AHRI_ZED): Promise<void> {
    fixture.componentRef.setInput('matchup', matchup);
    fixture.componentRef.setInput('nomAdversaire', matchup.opponentId);
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(PartiesDuMatchup);
  });

  afterEach(() => http.verify());

  it('demande 5 parties du matchup, puis 5 de plus', async () => {
    await afficher();
    http.expectOne(`${URL}&count=5`).flush(liste([partie('1'), partie('2')], true));
    await fixture.whenStable();

    [...element().querySelectorAll('button')].find((b) => b.textContent?.includes('Voir 5 de plus'))!.click();

    http.expectOne(`${URL}&count=10`).flush(liste([partie('1'), partie('2'), partie('3')]));
    await fixture.whenStable();
    expect(element().querySelectorAll('li.partie')).toHaveLength(3);
    expect(element().textContent).not.toContain('Voir 5 de plus');
  });

  it('met mes chiffres et ceux de mon adversaire face à face, mon équipe en premier', async () => {
    await afficher();
    http.expectOne(`${URL}&count=5`).flush(liste([partie('1')]));
    await fixture.whenStable();

    const ligne = element().querySelector('li.partie')!;
    expect(element().querySelector('h2')?.textContent).toBe('Mes parties contre Zed');
    expect(ligne.querySelector('.mien')?.textContent).toContain('8 / 2 / 5');
    expect(ligne.querySelector('.mien')?.textContent).toContain('210 CS');
    expect(ligne.querySelector('.sien')?.textContent).toContain('185 CS');
    expect(ligne.querySelector('.sien')?.textContent).toContain('3 / 7 / 2');
    expect(ligne.querySelectorAll('.sien app-portrait')).toHaveLength(2);
    expect(ligne.querySelector('.centre')?.textContent).toContain('Victoire');
    expect(ligne.querySelector('.centre')?.textContent).toContain('28:14');
    const equipes = [...ligne.querySelectorAll('.equipe')];
    expect(equipes[0].querySelector('app-portrait')?.getAttribute('aria-label') ?? equipes[0].textContent).toBeDefined();
    expect(equipes[0].querySelector('.contour-moi')).not.toBeNull();
    expect(equipes[1].querySelector('.contour-adverse')).not.toBeNull();
    expect(ligne.classList).toContain('victoire');
  });

  it("dit que les chiffres de l'adversaire sont inconnus quand Riot ne les a pas donnés", async () => {
    await afficher();
    const sansAdversaire = partie('1');
    sansAdversaire.details!.opponent = null;
    http.expectOne(`${URL}&count=5`).flush(liste([sansAdversaire]));
    await fixture.whenStable();

    expect(element().querySelector('.sien')?.textContent).toContain('Chiffres inconnus');
  });

  it("repart des 5 dernières parties quand le matchup change", async () => {
    await afficher();
    http.expectOne(`${URL}&count=5`).flush(liste([partie('1')], true));
    await fixture.whenStable();
    [...element().querySelectorAll('button')].find((b) => b.textContent?.includes('Voir 5 de plus'))!.click();
    http.expectOne(`${URL}&count=10`).flush(liste([partie('1')]));

    await afficher({ ...AHRI_ZED, opponentId: 'Garen' });

    http.expectOne('/api/games?championId=Ahri&opponentId=Garen&role=Mid&count=5').flush(liste([]));
    await fixture.whenStable();
    expect(element().textContent).toContain('Aucune partie sur ce matchup');
  });
});
