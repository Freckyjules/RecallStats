import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { ChoixMatchup } from './choix-matchup';

describe('ChoixMatchup', () => {
  let fixture: ComponentFixture<ChoixMatchup>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const ouvrir = () => element().querySelector<HTMLButtonElement>('button[type="submit"]')!;

  async function taper(champ: number, texte: string, trouves: string[]): Promise<HTMLInputElement> {
    const entree = element().querySelectorAll<HTMLInputElement>('input')[champ];
    entree.value = texte;
    entree.dispatchEvent(new Event('input'));
    http
      .expectOne((r) => r.url === '/api/matchups/champions' && r.params.get('search') === texte)
      .flush(trouves.map((id) => ({ id, name: id, imageUrl: '' })));
    await fixture.whenStable();
    return entree;
  }

  beforeEach(async () => {
    TestBed.configureTestingModule({ imports: [ChoixMatchup], providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ChoixMatchup);
    await fixture.whenStable();
  });

  it('ouvre le matchup choisi à la souris et au clavier', async () => {
    const naviguer = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    expect(ouvrir().disabled).toBe(true);

    await taper(0, 'ah', ['Ahri']);
    element().querySelector('li')!.dispatchEvent(new MouseEvent('mousedown'));
    const adversaire = await taper(1, 'e', ['Ekko', 'Zed']);
    adversaire.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowDown' }));
    adversaire.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter' }));
    [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === 'Mid')!.click();
    await fixture.whenStable();
    expect(ouvrir().disabled).toBe(false);
    element().querySelector('form')!.dispatchEvent(new Event('submit'));

    expect(naviguer).toHaveBeenCalledWith(['/matchup', 'Ahri', 'Zed', 'Mid']);
  });

  it('oublie le champion dès que le texte change', async () => {
    await taper(0, 'ah', ['Ahri']);
    element().querySelector('li')!.dispatchEvent(new MouseEvent('mousedown'));
    await taper(0, 'ahr', ['Ahri']);

    expect(ouvrir().disabled).toBe(true);
  });
});
