import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ComptePage } from './compte-page';

const SERVEURS = [
  { code: 'EUW', name: 'Europe Ouest', isDefault: true },
  { code: 'NA', name: 'Amérique du Nord', isDefault: false },
];
const ZEPHYR = { riotId: 'Zephyr#EUW', gameName: 'Zephyr', tagLine: 'EUW', region: 'EUW' };

describe('ComptePage', () => {
  let fixture: ComponentFixture<ComptePage>;
  let http: HttpTestingController;

  const element = () => fixture.nativeElement as HTMLElement;

  async function ouvrir(compte: 'aucun' | typeof ZEPHYR): Promise<void> {
    fixture = TestBed.createComponent(ComptePage);
    fixture.detectChanges();
    http.expectOne('/api/tracked-account/regions').flush(SERVEURS);
    const lecture = http.expectOne('/api/tracked-account');
    if (compte === 'aucun') {
      lecture.flush({ code: 'TrackedAccount.NoneTracked' }, { status: 404, statusText: 'Not Found' });
    } else {
      lecture.flush(compte);
    }
    await fixture.whenStable();
  }

  async function declarer(riotId: string): Promise<void> {
    const champ = element().querySelector<HTMLInputElement>('input[name="riotId"]')!;
    champ.value = riotId;
    champ.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    element().querySelector<HTMLFormElement>('form')!.dispatchEvent(new Event('submit'));
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ComptePage],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    // Les statistiques affichées sous le compte ont leurs propres tests.
    http.match((r) => r.url !== '/api/tracked-account');
    http.verify();
  });

  it("demande le Riot ID avec EUW présélectionné quand aucun compte n'est suivi", async () => {
    await ouvrir('aucun');

    expect(element().querySelector('input[name="riotId"]')).not.toBeNull();
    expect(element().querySelector<HTMLSelectElement>('select')!.value).toBe('EUW');
  });

  it('affiche le compte suivi sans demander de Riot ID', async () => {
    await ouvrir(ZEPHYR);

    expect(element().querySelector('.riot-id')?.textContent).toContain('Zephyr#EUW');
    expect(element().querySelector('input[name="riotId"]')).toBeNull();
  });

  it('affiche le compte renvoyé par Riot après la déclaration', async () => {
    await ouvrir('aucun');
    await declarer('zephyr#euw');

    const envoi = http.expectOne({ method: 'PUT', url: '/api/tracked-account' });
    expect(envoi.request.body).toEqual({ riotId: 'zephyr#euw', region: 'EUW' });
    envoi.flush(ZEPHYR);
    await fixture.whenStable();

    expect(element().querySelector('.riot-id')?.textContent).toContain('Zephyr#EUW');
  });

  it("affiche le message d'après le code quand aucun joueur ne correspond", async () => {
    await ouvrir('aucun');
    await declarer('Inconnu#0000');

    http
      .expectOne({ method: 'PUT', url: '/api/tracked-account' })
      .flush({ code: 'TrackedAccount.PlayerNotFound', detail: 'texte ignoré' }, { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(element().querySelector('.message-erreur')?.textContent).toContain('Aucun joueur trouvé avec ce Riot ID sur ce serveur');
  });

  it('prévient quand le service Riot est indisponible', async () => {
    await ouvrir('aucun');
    await declarer('Zephyr#EUW');

    http
      .expectOne({ method: 'PUT', url: '/api/tracked-account' })
      .flush({ code: 'ExternalService.Unavailable' }, { status: 503, statusText: 'Service Unavailable' });
    await fixture.whenStable();

    expect(element().querySelector('.message-erreur')?.textContent).toContain(
      'Service Riot indisponible, réessayez dans quelques instants',
    );
  });

  it('affiche un autre joueur suivi en un clic', async () => {
    const nova = { riotId: 'Nova#NA1', gameName: 'Nova', tagLine: 'NA1', region: 'NA' };
    await ouvrir(ZEPHYR);
    element().querySelector<HTMLButtonElement>('.compte button')!.click();
    http.expectOne('/api/tracked-account/all').flush([nova, ZEPHYR]);
    await fixture.whenStable();
    const boutons = [...element().querySelectorAll<HTMLButtonElement>('app-joueurs-suivis button')];
    expect(boutons.map((b) => b.disabled)).toEqual([false, true]);

    boutons[0].click();
    const envoi = http.expectOne({ method: 'PUT', url: '/api/tracked-account' });
    expect(envoi.request.body).toEqual({ riotId: 'Nova#NA1', region: 'NA' });
    envoi.flush(nova);
    await fixture.whenStable();

    expect(element().querySelector('.riot-id')?.textContent).toContain('Nova#NA1');
  });

  it('garde le compte suivi quand le joueur annule le changement', async () => {
    await ouvrir(ZEPHYR);
    element().querySelector<HTMLButtonElement>('.compte button')!.click();
    await fixture.whenStable();

    element().querySelector<HTMLButtonElement>('app-formulaire-compte button.bouton-secondaire')!.click();
    await fixture.whenStable();

    expect(element().querySelector('.riot-id')?.textContent).toContain('Zephyr#EUW');
  });
});
