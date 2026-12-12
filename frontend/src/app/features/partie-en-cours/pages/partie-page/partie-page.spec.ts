import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { LiveGame } from '../../../../core/partie/live-game';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { PartiePage } from './partie-page';

const ATTENTE: LiveGame = { status: 'Waiting', champion: null, otherRiotId: null, notePrompt: null };

describe('PartiePage', () => {
  let fixture: ComponentFixture<PartiePage>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;

  async function afficher(partie: LiveGame): Promise<void> {
    TestBed.inject(SuiviPartie).remplacer(partie);
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [PartiePage], providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(PartiePage);
  });

  afterEach(() => {
    TestBed.inject(SuiviPartie).arreter();
    TestBed.inject(SynchroParties).arreter();
  });

  it.each([
    [ATTENTE, "En attente d'une partie"],
    [{ ...ATTENTE, status: 'UnsupportedMode' } as LiveGame, 'Mode non pris en charge'],
    [{ ...ATTENTE, status: 'InGame', champion: { id: 'Ahri', name: 'Ahri', imageUrl: '' } } as LiveGame, 'Ahri'],
  ])('affiche la situation %#', async (partie, attendu) => {
    await afficher(partie);

    expect(element().querySelector('h1')?.textContent).toContain(attendu);
  });

  it('suit le compte qui joue sur le serveur du compte suivi', async () => {
    await afficher({ ...ATTENTE, status: 'OtherAccount', otherRiotId: 'Nova#EUW' });
    expect(element().textContent).toContain('Cette partie est jouée avec un autre compte que le compte suivi');

    element().querySelector('button')!.click();
    http.expectOne({ method: 'GET', url: '/api/tracked-account' }).flush({ region: 'EUW' });
    const envoi = http.expectOne({ method: 'PUT', url: '/api/tracked-account' });

    expect(envoi.request.body).toEqual({ riotId: 'Nova#EUW', region: 'EUW' });
    envoi.flush({});
    http.expectOne('/api/live-game');
  });
});
