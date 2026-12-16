import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PlayerStats, QueueStats } from '../../models/player-stats';
import { Statistiques } from './statistiques';

function file(valeurs: Partial<QueueStats>): QueueStats {
  return {
    queue: 'SoloDuo',
    queueLabel: 'Solo/Duo',
    isRanked: true,
    tier: 'GOLD',
    rankLabel: 'Or II',
    leaguePoints: 45,
    wins: 40,
    losses: 35,
    games: 75,
    winRate: 53.3,
    ...valeurs,
  };
}

function stats(valeurs: Partial<PlayerStats> = {}): PlayerStats {
  return {
    period: 'Season',
    from: null,
    to: null,
    updatedAt: new Date().toISOString(),
    refreshFailed: false,
    queues: [
      file({}),
      file({ queue: 'Flex', queueLabel: 'Flex', isRanked: false, tier: '', rankLabel: 'Non classé', leaguePoints: 0, wins: 0, losses: 0, games: 0, winRate: 0 }),
    ],
    ...valeurs,
  };
}

describe('Statistiques', () => {
  let fixture: ComponentFixture<Statistiques>;
  let http: HttpTestingController;

  const element = () => fixture.nativeElement as HTMLElement;
  const texte = () => element().textContent ?? '';
  const requete = (): TestRequest => http.expectOne((r) => r.url === '/api/player-stats');

  async function ouvrir(): Promise<TestRequest> {
    fixture = TestBed.createComponent(Statistiques);
    fixture.componentRef.setInput('compte', 'Zephyr#EUW');
    fixture.detectChanges();
    return requete();
  }

  async function repondre(r: TestRequest, corps: PlayerStats): Promise<void> {
    r.flush(corps);
    await fixture.whenStable();
  }

  async function echouer(r: TestRequest, code: string, status: number): Promise<void> {
    r.flush({ code }, { status, statusText: 'Erreur' });
    await fixture.whenStable();
  }

  function cliquer(libelle: string): void {
    const bouton = [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === libelle);
    bouton!.click();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [Statistiques],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    // La courbe d'évolution, les stats par rôle et la liste des parties ont leurs propres tests.
    http.match((r) => ['/api/rank-history', '/api/role-stats', '/api/champion-stats', '/api/games'].includes(r.url));
    http.verify();
  });

  it('demande la saison en cours par défaut et affiche Solo/Duo avant Flex', async () => {
    const r = await ouvrir();
    expect(r.request.params.get('period')).toBe('Season');
    await repondre(r, stats());

    const cartes = [...element().querySelectorAll('app-carte-rang')].map((c) => c.textContent ?? '');
    expect(cartes[0]).toContain('Solo/Duo');
    expect(cartes[0]).toContain('Or II');
    expect(cartes[0]).toContain('45 LP');
    expect(cartes[0]).toContain('53,3 %');
    expect(cartes[1]).toContain('Non classé');
    expect(cartes[1]).toContain('Aucune partie sur cette période');
  });

  it('recharge les statistiques quand on choisit les 30 derniers jours', async () => {
    await repondre(await ouvrir(), stats());

    cliquer('30 derniers jours');

    expect(requete().request.params.get('period')).toBe('Last30Days');
  });

  it('envoie les deux dates choisies', async () => {
    await repondre(await ouvrir(), stats());
    cliquer('Entre deux dates');
    await fixture.whenStable();
    for (const [nom, valeur] of [['debut', '2026-11-01'], ['fin', '2026-11-15']]) {
      const champ = element().querySelector<HTMLInputElement>(`input[name="${nom}"]`)!;
      champ.value = valeur;
      champ.dispatchEvent(new Event('input'));
    }

    cliquer('Appliquer');

    const params = requete().request.params;
    expect([params.get('period'), params.get('from'), params.get('to')]).toEqual(['Custom', '2026-11-01', '2026-11-15']);
  });

  it('propose d’actualiser une fois les dates appliquées', async () => {
    await repondre(await ouvrir(), stats());
    cliquer('Entre deux dates');
    await fixture.whenStable();
    const bouton = () => element().querySelector('.actions button')?.textContent?.trim();
    expect(bouton()).toBe('Appliquer');

    cliquer('Appliquer');
    await repondre(requete(), stats());

    expect(bouton()).toBe('Actualiser');
  });

  it('affiche le refus de la période sous le choix des dates', async () => {
    await repondre(await ouvrir(), stats());
    cliquer('Entre deux dates');
    await fixture.whenStable();
    cliquer('Appliquer');

    await echouer(requete(), 'PlayerStats.InvalidPeriod', 400);

    expect(element().querySelector('.erreur-periode')?.textContent).toContain('La date de fin doit être après la date de début');
  });

  it("garde les dernières statistiques et le signale quand l'actualisation échoue", async () => {
    const ilYADeuxHeures = new Date(Date.now() - 2 * 3600_000).toISOString();
    await repondre(await ouvrir(), stats({ updatedAt: ilYADeuxHeures }));

    cliquer('Actualiser');
    await echouer(requete(), 'ExternalService.Unavailable', 503);

    expect(texte()).toContain('Or II');
    expect(texte()).toContain('La mise à jour a échoué');
    expect(texte()).toContain('Dernière mise à jour : il y a 2 h');
  });

  it("prévient quand aucune statistique n'a jamais pu être chargée", async () => {
    await echouer(await ouvrir(), 'ExternalService.Unavailable', 503);

    expect(texte()).toContain('Service Riot indisponible, réessayez dans quelques instants');
  });
});
