import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { SynchroParties } from '../../../../core/synchro/synchro-parties';
import { ChoixMatchup } from './choix-matchup';

describe('ChoixMatchup', () => {
  let fixture: ComponentFixture<ChoixMatchup>;
  let http: HttpTestingController;
  const element = () => fixture.nativeElement as HTMLElement;
  const ouvrir = () => element().querySelector<HTMLButtonElement>('button[type="submit"]');
  const champion = (id: string) => ({ id, name: id, imageUrl: '' });
  const role = (libelle: string) => [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === libelle)!.click();

  async function choisir(champ: number, id: string): Promise<void> {
    await taper(champ, id, [id]);
    element().querySelector('li')!.dispatchEvent(new MouseEvent('mousedown'));
    await fixture.whenStable();
  }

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
    expect(ouvrir()).toBeNull();

    await taper(0, 'ah', ['Ahri']);
    element().querySelector('li')!.dispatchEvent(new MouseEvent('mousedown'));
    const adversaire = await taper(1, 'e', ['Ekko', 'Zed']);
    adversaire.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowDown' }));
    adversaire.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter' }));
    [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === 'Mid')!.click();
    await fixture.whenStable();
    expect(ouvrir()).not.toBeNull();
    element().querySelector('form')!.dispatchEvent(new Event('submit'));

    expect(naviguer).toHaveBeenCalledWith(['/matchup', 'Ahri', 'Zed', 'Mid']);
  });

  it('oublie le champion dès que le texte change', async () => {
    role('Mid');
    await choisir(0, 'Ahri');
    await choisir(1, 'Zed');
    expect(ouvrir()).not.toBeNull();
    await taper(0, 'ahr', ['Ahri']);

    expect(ouvrir()).toBeNull();
  });

  it('montre mon résultat sur le matchup, dans mon rôle habituel', async () => {
    fixture.componentRef.setInput('roleParDefaut', 'Top');
    await choisir(0, 'Mordekaiser');
    await choisir(1, 'Malphite');

    const lecture = http.expectOne((r) => r.url === '/api/matchups');
    expect(lecture.request.params.get('role')).toBe('Top');
    lecture.flush({ champion: champion('Mordekaiser'), opponent: champion('Malphite'), role: 'Top', roleLabel: 'Top', games: 13, wins: 5, winRate: 38.5 });
    http.expectOne((r) => r.url === '/api/matchup-notes').flush([{ id: 1 }]);
    await fixture.whenStable();

    expect(element().querySelector('.resultat')?.textContent).toContain('38,5 % de victoires');
    expect(element().querySelector('.resultat')?.textContent).toContain('13 parties · 1 note');
  });

  it("liste mes champions contre l'adversaire quand je n'ai pas choisi le mien", async () => {
    role('Top');
    await choisir(1, 'Malphite');

    const commun = { opponent: champion('Malphite'), role: 'Top', roleLabel: 'Top', notesCount: 0 };
    const demande = http.expectOne((r) => r.url === '/api/matchups/against');
    expect(demande.request.params.get('opponentId')).toBe('Malphite');
    demande.flush([
      { ...commun, champion: champion('Sett'), games: 4, wins: 3, winRate: 75 },
      { ...commun, champion: champion('Mordekaiser'), games: 13, wins: 5, winRate: 38.5 },
    ]);
    await fixture.whenStable();

    const lignes = [...element().querySelectorAll('app-liste-matchups a')].map((l) => l.textContent ?? '');
    expect(lignes[0]).toContain('Sett');
    expect(lignes[0]).toContain('Peu de parties');
    expect(lignes[1]).not.toContain('Peu de parties');
  });

  it("le dit quand l'adversaire n'a jamais été affronté, ou que l'API ne répond pas", async () => {
    role('Top');
    await choisir(1, 'Zed');
    http.expectOne((r) => r.url === '/api/matchups/against').flush([]);
    await fixture.whenStable();
    expect(element().textContent).toContain("Tu n'as jamais affronté Zed dans ce rôle.");

    TestBed.inject(SynchroParties).version.update((v) => v + 1);
    await fixture.whenStable();
    http.expectOne((r) => r.url === '/api/matchups/against').flush(null, { status: 503, statusText: 'Indisponible' });
    await fixture.whenStable();
    expect(element().textContent).toContain("Le résultat n'a pas pu être chargé.");
  });
});
