import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AccountProfile } from '../../models/account-profile';
import { CarteCompte, resumerHistorique } from './carte-compte';

const ZEPHYR = { riotId: 'Zephyr#EUW', gameName: 'Zephyr', tagLine: 'EUW', region: 'EUW' };
const PROFIL: AccountProfile = {
  profileIconUrl: 'https://images.test/profileicon/4568.png',
  summonerLevel: 412,
  bannerChampion: { id: 'Mordekaiser', name: 'Mordekaiser', imageUrl: '', splashUrl: 'https://images.test/splash/Mordekaiser_0.jpg' },
  trackedSince: '2026-12-02T12:00:00+00:00',
  gamesCount: 214,
  notesCount: 37,
};

describe('CarteCompte', () => {
  let fixture: ComponentFixture<CarteCompte>;
  let http: HttpTestingController;

  const element = () => fixture.nativeElement as HTMLElement;

  async function ouvrir(reponse: AccountProfile | 'panne'): Promise<void> {
    fixture = TestBed.createComponent(CarteCompte);
    fixture.componentRef.setInput('compte', ZEPHYR);
    fixture.detectChanges();
    await fixture.whenStable();
    const requete = http.expectOne('/api/tracked-account/profile');
    if (reponse === 'panne') {
      requete.flush(null, { status: 503, statusText: 'Service Unavailable' });
    } else {
      requete.flush(reponse);
    }
    await fixture.whenStable();
  }

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [CarteCompte],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it("affiche l'icône de profil et le niveau", async () => {
    await ouvrir(PROFIL);

    expect(element().querySelector<HTMLImageElement>('.icone img')!.src).toBe(PROFIL.profileIconUrl);
    expect(element().querySelector('.niveau')?.textContent).toBe('412');
  });

  it("met l'illustration du champion le plus joué dans le bandeau", async () => {
    await ouvrir(PROFIL);

    const bandeau = element().querySelector<HTMLElement>('.bandeau')!;
    expect(bandeau.classList).toContain('illustre');
    expect(bandeau.style.backgroundImage).toContain('Mordekaiser_0.jpg');
  });

  it("laisse le bandeau uni tant qu'aucune partie n'est enregistrée", async () => {
    await ouvrir({ ...PROFIL, bannerChampion: null, gamesCount: 0 });

    const bandeau = element().querySelector<HTMLElement>('.bandeau')!;
    expect(bandeau.classList).not.toContain('illustre');
    expect(bandeau.style.backgroundImage).toBe('');
  });

  it("affiche l'historique gardé par RecallStats", async () => {
    await ouvrir(PROFIL);

    expect(element().querySelector('.historique')?.textContent).toBe('Suivi depuis le 2 décembre 2026 · 214 parties enregistrées · 37 notes');
  });

  it("affiche l'initiale sans niveau quand Riot ne donne pas l'icône", async () => {
    await ouvrir({ ...PROFIL, profileIconUrl: '', summonerLevel: null });

    expect(element().querySelector('.icone .initiale')?.textContent).toBe('Z');
    expect(element().querySelector('.niveau')).toBeNull();
  });

  it('garde le Riot ID et le bouton quand le profil ne se charge pas', async () => {
    await ouvrir('panne');

    expect(element().querySelector('.riot-id')?.textContent).toContain('Zephyr#EUW');
    expect(element().querySelector('.historique')).toBeNull();
    expect(element().querySelector('.icone .initiale')?.textContent).toBe('Z');
  });

  it('demande un autre compte au clic sur « Changer de compte »', async () => {
    await ouvrir(PROFIL);
    let demande = false;
    fixture.componentInstance.changer.subscribe(() => (demande = true));

    element().querySelector<HTMLButtonElement>('button')!.click();

    expect(demande).toBe(true);
  });
});

describe('resumerHistorique', () => {
  it('accorde au singulier et dit « aucune » à zéro', () => {
    expect(resumerHistorique({ ...PROFIL, gamesCount: 1, notesCount: 0 })).toBe(
      'Suivi depuis le 2 décembre 2026 · 1 partie enregistrée · aucune note',
    );
  });
});
