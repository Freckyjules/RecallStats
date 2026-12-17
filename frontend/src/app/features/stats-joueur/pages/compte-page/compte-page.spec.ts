import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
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
    if (compte !== 'aucun') {
      TestBed.inject(CompteAffiche).choisir(compte);
    }
    fixture = TestBed.createComponent(ComptePage);
    fixture.detectChanges();
    http.expectOne('/api/tracked-account/regions').flush(SERVEURS);
    if (compte !== 'aucun') {
      http.expectOne('/api/tracked-account').flush(compte);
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
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    // Les statistiques affichées sous le compte ont leurs propres tests.
    http.match((r) => r.url !== '/api/tracked-account');
    http.verify();
    TestBed.inject(SuiviPartie).arreter();
    TestBed.inject(SynchroParties).arreter();
    localStorage.clear();
  });

  it("demande le Riot ID avec EUW présélectionné quand aucun compte n'est choisi sur cet appareil", async () => {
    await ouvrir('aucun');

    expect(element().querySelector('input[name="riotId"]')).not.toBeNull();
    expect(element().querySelector<HTMLSelectElement>('select')!.value).toBe('EUW');
  });

  it('affiche le compte suivi sans demander de Riot ID', async () => {
    await ouvrir(ZEPHYR);

    expect(element().querySelector('.riot-id')?.textContent).toContain('Zephyr#EUW');
    expect(element().querySelector('input[name="riotId"]')).toBeNull();
  });

  it("propose les joueurs suivis quand l'API ne connaît plus le compte de cet appareil", async () => {
    TestBed.inject(CompteAffiche).choisir(ZEPHYR);
    fixture = TestBed.createComponent(ComptePage);
    fixture.detectChanges();
    http.expectOne('/api/tracked-account/regions').flush(SERVEURS);
    http.expectOne('/api/tracked-account').flush({ code: 'TrackedAccount.NoneTracked' }, { status: 404, statusText: 'Not Found' });
    http.expectOne('/api/tracked-account/all').flush([ZEPHYR]);
    await fixture.whenStable();

    expect(element().querySelector('app-joueurs-suivis button')?.textContent).toContain('Zephyr#EUW');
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
    element().querySelector<HTMLButtonElement>('app-carte-compte button')!.click();
    http.expectOne('/api/tracked-account/all').flush([nova, ZEPHYR]);
    await fixture.whenStable();
    const boutons = [...element().querySelectorAll<HTMLButtonElement>('app-joueurs-suivis button')];
    expect(boutons.map((b) => b.disabled)).toEqual([false, true]);
    expect(TestBed.inject(CompteAffiche).joueur()?.riotId).toBe('Zephyr#EUW');

    boutons[0].click();
    const envoi = http.expectOne({ method: 'PUT', url: '/api/tracked-account' });
    expect(envoi.request.body).toEqual({ riotId: 'Nova#NA1', region: 'NA' });
    envoi.flush(nova);
    await fixture.whenStable();

    expect(element().querySelector('.riot-id')?.textContent).toContain('Nova#NA1');
    expect(TestBed.inject(CompteAffiche).joueur()).toEqual({ riotId: 'Nova#NA1', region: 'NA' });
  });

  it("s'ouvre sur le choix d'un autre compte depuis l'en-tête, puis revient aux statistiques", async () => {
    const nova = { riotId: 'Nova#NA1', gameName: 'Nova', tagLine: 'NA1', region: 'NA' };
    const navigation = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
    TestBed.inject(CompteAffiche).choisir(ZEPHYR);
    fixture = TestBed.createComponent(ComptePage);
    fixture.componentRef.setInput('changer', true);
    fixture.detectChanges();
    http.expectOne('/api/tracked-account/regions').flush(SERVEURS);
    http.expectOne('/api/tracked-account/all').flush([nova, ZEPHYR]);
    await fixture.whenStable();

    expect(element().querySelector('h1')?.textContent).toBe('Changer de compte');
    [...element().querySelectorAll<HTMLButtonElement>('app-joueurs-suivis button')][0].click();
    http.expectOne({ method: 'PUT', url: '/api/tracked-account' }).flush(nova);
    await fixture.whenStable();

    expect(TestBed.inject(CompteAffiche).joueur()?.riotId).toBe('Nova#NA1');
    expect(navigation).toHaveBeenCalledWith('/');
  });

  it('garde le compte suivi quand le joueur annule le changement', async () => {
    await ouvrir(ZEPHYR);
    element().querySelector<HTMLButtonElement>('app-carte-compte button')!.click();
    await fixture.whenStable();

    element().querySelector<HTMLButtonElement>('app-formulaire-compte button.bouton-secondaire')!.click();
    await fixture.whenStable();

    expect(element().querySelector('.riot-id')?.textContent).toContain('Zephyr#EUW');
  });
});
