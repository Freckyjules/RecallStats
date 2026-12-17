import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CompteAffiche } from '../../compte/compte-affiche';
import { EnTete } from './en-tete';

describe('EnTete', () => {
  let http: HttpTestingController;
  let fixture: ComponentFixture<EnTete>;
  const element = () => fixture.nativeElement as HTMLElement;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
    localStorage.clear();
  });

  it('montre le compte affiché avec son icône et son niveau, et mène à la page du compte', async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    fixture = TestBed.createComponent(EnTete);
    await fixture.whenStable();
    http.expectOne('/api/tracked-account/profile').flush({ profileIconUrl: 'https://exemple.test/icone.png', summonerLevel: 223 });
    await fixture.whenStable();

    const lien = element().querySelector<HTMLAnchorElement>('a.compte')!;
    expect(lien.getAttribute('href')).toBe('/compte');
    expect(lien.querySelector('.pseudo')?.textContent).toBe('Zephyr');
    expect(lien.querySelector('img')?.getAttribute('src')).toBe('https://exemple.test/icone.png');
    expect(lien.querySelector('.niveau')?.textContent).toBe('223');
  });

  it("garde l'initiale quand le profil ne se lit pas", async () => {
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    fixture = TestBed.createComponent(EnTete);
    await fixture.whenStable();
    http.expectOne('/api/tracked-account/profile').flush(null, { status: 503, statusText: 'Service Unavailable' });
    await fixture.whenStable();

    expect(element().querySelector('.initiale')?.textContent).toBe('Z');
    expect(element().querySelector('.niveau')).toBeNull();
  });

  it("n'affiche pas de compte tant qu'aucun n'est choisi", async () => {
    fixture = TestBed.createComponent(EnTete);
    await fixture.whenStable();

    expect(element().querySelector('a.compte')).toBeNull();
  });
});
