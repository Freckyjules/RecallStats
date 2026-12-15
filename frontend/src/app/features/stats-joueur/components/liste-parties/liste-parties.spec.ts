import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Partie } from '../../models/partie';
import { ListeParties } from './liste-parties';

const champion = (id: string) => ({ id, name: id, imageUrl: '' });
const partie = (valeurs: Partial<Partie> = {}): Partie => ({
  matchId: 'EUW1_1',
  gameEndAt: new Date(Date.now() - 8 * 3_600_000).toISOString(),
  queueLabel: 'Solo/Duo',
  win: true,
  isRemake: false,
  hasLeaguePoints: true,
  leaguePointsChange: 20,
  champion: champion('Mordekaiser'),
  opponent: champion('Teemo'),
  role: 'Top',
  details: {
    kills: 9,
    deaths: 7,
    assists: 2,
    creepScore: 214,
    killParticipation: 35,
    durationSeconds: 1764,
    items: [{ name: 'Créateur de failles', imageUrl: '' }],
    keystone: { name: 'Conquérant', imageUrl: '' },
    summonerSpells: [{ name: 'Saut éclair', imageUrl: '' }],
    blueTeam: [champion('Teemo'), champion('Syndra')],
    redTeam: [champion('Mordekaiser'), champion('Kayn')],
  },
  ...valeurs,
});

describe('ListeParties', () => {
  let fixture: ComponentFixture<ListeParties>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const requete = (): TestRequest => http.expectOne((r) => r.url === '/api/games');
  const bouton = (libelle: string) => [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === libelle);

  async function repondre(games: Partie[], reste = {}): Promise<void> {
    requete().flush({ games, hasMore: false, hasMissingDetails: false, ...reste });
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ListeParties);
    fixture.componentRef.setInput('type', null);
    fixture.componentRef.setInput('version', 0);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('montre le résultat, le mode puis les LP, et le détail de la partie', async () => {
    await repondre([partie()]);

    const lignes = [...element().querySelectorAll('.resultat > *')].map((e) => e.textContent?.trim());
    expect(lignes).toEqual(['Victoire', 'Solo/Duo · il y a 8 h - 00 min', '▲ +20 LP']);
    expect(element().querySelector('.score')?.textContent).toContain('9 / 7 / 2');
    expect(element().querySelector('.score')?.textContent).toContain('214 CS · 35 % des kills');
    expect(element().querySelector('.score')?.textContent).toContain('Durée 29 min 24 s');
    expect([...element().querySelectorAll('.moi')].map((e) => e.querySelector('[aria-label]')?.getAttribute('aria-label'))).toEqual(['Mordekaiser']);
    expect(element().querySelector('a')?.getAttribute('href')).toBe('/matchup/Mordekaiser/Teemo/Top');
  });

  it('montre une flèche vers le bas pour les LP perdus', async () => {
    await repondre([partie({ win: false, leaguePointsChange: -21 })]);

    expect(element().querySelector('.lp')?.textContent?.trim()).toBe('▼ −21 LP');
  });

  it("n'a pas de ligne de LP hors classement, et dit quand ils sont inconnus", async () => {
    await repondre([
      partie({ matchId: '1', queueLabel: 'Normale', hasLeaguePoints: false, leaguePointsChange: null }),
      partie({ matchId: '2', leaguePointsChange: null }),
    ]);

    const [normale, classee] = [...element().querySelectorAll('.resultat')].map((e) => e.textContent);
    expect(normale).not.toContain('LP');
    expect(classee).toContain('LP inconnus');
  });

  it('montre une partie sans détail, sans lien si son adversaire est inconnu', async () => {
    await repondre([partie({ details: null, opponent: null })], { hasMissingDetails: true });

    expect(element().textContent).toContain('Détail indisponible');
    expect(element().textContent).toContain("Le détail de certaines parties n'a pas pu être lu chez Riot");
    expect(element().querySelector('a')?.hasAttribute('href')).toBe(false);
  });

  it('demande 10 parties de plus, puis repart de 10 quand le type de partie change', async () => {
    await repondre([partie()], { hasMore: true });

    bouton('Voir plus')!.click();
    const suite = requete();
    expect(suite.request.params.get('count')).toBe('20');
    suite.flush({ games: [partie()], hasMore: true, hasMissingDetails: false });
    await fixture.whenStable();

    fixture.componentRef.setInput('type', 'Flex');
    fixture.detectChanges();
    const flex = requete();
    expect([flex.request.params.get('count'), flex.request.params.get('queue')]).toEqual(['10', 'Flex']);
    flex.flush({ games: [], hasMore: false, hasMissingDetails: false });
    await fixture.whenStable();
    expect(element().textContent).toContain('Aucune partie');
    expect(bouton('Voir plus')).toBeUndefined();
  });
});
