import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ListeNotes } from './liste-notes';

describe('ListeNotes', () => {
  let fixture: ComponentFixture<ListeNotes>;
  let http: HttpTestingController;
  let changements: number;
  const element = () => fixture.nativeElement as HTMLElement;
  const bouton = (texte: string) => [...element().querySelectorAll('button')].find((b) => b.textContent?.trim() === texte)!;

  async function cliquer(texte: string): Promise<void> {
    bouton(texte).click();
    await fixture.whenStable();
  }

  async function demanderSuppression(): Promise<void> {
    await cliquer('Supprimer');
    http
      .expectOne((r) => r.method === 'DELETE' && r.params.get('confirmed') === 'false')
      .flush({ code: 'MatchupNote.ConfirmationRequired' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();
  }

  beforeEach(async () => {
    TestBed.configureTestingModule({ imports: [ListeNotes], providers: [provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ListeNotes);
    fixture.componentRef.setInput('notes', [{ id: 7, heading: '11/12/2026 · Défaite', win: false, text: 'Garder le flash' }]);
    changements = 0;
    fixture.componentInstance.change.subscribe(() => changements++);
    await fixture.whenStable();
  });

  afterEach(() => http.verify());

  it('demande une confirmation, puis supprime', async () => {
    await demanderSuppression();
    expect(element().textContent).toContain('Supprimer cette note ?');
    expect(changements).toBe(0);

    await cliquer('Supprimer');
    http.expectOne((r) => r.method === 'DELETE' && r.params.get('confirmed') === 'true').flush(null);

    expect(changements).toBe(1);
  });

  it('garde la note quand la suppression est annulée', async () => {
    await demanderSuppression();

    await cliquer('Annuler');

    expect(element().textContent).toContain('Garder le flash');
    expect(element().textContent).not.toContain('Supprimer cette note ?');
    expect(changements).toBe(0);
  });

  it("modifie le texte d'une note", async () => {
    await cliquer('Modifier');
    const zone = element().querySelector('textarea')!;
    expect(zone.value).toBe('Garder le flash');
    zone.value = 'Garder le flash ET le Zhonya';
    zone.dispatchEvent(new Event('input'));
    await fixture.whenStable();

    await cliquer('Enregistrer');
    const envoi = http.expectOne({ method: 'PUT', url: '/api/matchup-notes/7' });

    expect(envoi.request.body).toEqual({ text: 'Garder le flash ET le Zhonya' });
    envoi.flush({});
    expect(changements).toBe(1);
  });
});
