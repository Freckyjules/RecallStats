import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { Debrief, notesVides } from '../../models/debrief';
import { DebriefPage } from './debrief-page';

const DEBRIEF: Debrief = {
  game: {
    matchId: 'EUW1_1',
    gameEndAt: new Date().toISOString(),
    queueLabel: 'Solo/Duo',
    champion: { id: 'Mordekaiser', name: 'Mordekaiser', imageUrl: '' },
    opponent: { id: 'Teemo', name: 'Teemo', imageUrl: '' },
    role: 'Top',
    roleLabel: 'Top',
    win: true,
    kills: 7,
    deaths: 3,
    assists: 9,
    creepScore: 214,
    opponentCreepScore: 200,
    durationSeconds: 1620,
    leaguePointsChange: 21,
  },
  isSaved: false,
  previous: [],
};

describe('DebriefPage', () => {
  let fixture: ComponentFixture<DebriefPage>;
  let http: HttpTestingController;
  let naviguer: ReturnType<typeof vi.spyOn>;
  const element = () => fixture.nativeElement as HTMLElement;

  async function ouvrir(debrief: Debrief = DEBRIEF): Promise<void> {
    fixture = TestBed.createComponent(DebriefPage);
    fixture.componentRef.setInput('matchId', 'EUW1_1');
    await fixture.whenStable();
    http.expectOne('/api/debriefs/EUW1_1').flush(debrief);
    await fixture.whenStable();
  }

  async function ecrire(texte: string): Promise<void> {
    const zone = element().querySelector<HTMLTextAreaElement>('textarea')!;
    zone.value = texte;
    zone.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  const bouton = (libelle: string) => [...element().querySelectorAll<HTMLButtonElement>('button')].find((b) => b.textContent?.trim() === libelle)!;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    http = TestBed.inject(HttpTestingController);
    naviguer = vi.spyOn(TestBed.inject(Router), 'navigateByUrl').mockResolvedValue(true);
  });

  afterEach(() => http.verify());

  it('résume la partie : score, CS avec leur écart, durée et LP', async () => {
    await ouvrir();

    expect(element().querySelector('h1')?.textContent).toBe('Mordekaiser contre Teemo');
    const chiffres = [...element().querySelectorAll('dd')].map((d) => d.textContent?.replace(/\s+/g, ' ').trim());
    expect(chiffres).toEqual(['7 / 3 / 9', '214 +14', '27 min', '+21']);
  });

  it('enregistre le point clé, puis revient aux statistiques', async () => {
    const noteEcrite = vi.spyOn(TestBed.inject(SuiviPartie), 'noteEcrite');
    await ouvrir();
    await ecrire('  Attendre la 6  ');

    bouton('Enregistrer le débrief').click();
    const envoi = http.expectOne({ method: 'POST', url: '/api/debriefs' });
    expect(envoi.request.body).toEqual({ matchId: 'EUW1_1', keyPoint: 'Attendre la 6', ratings: notesVides() });
    envoi.flush(null);
    await fixture.whenStable();

    expect(noteEcrite).toHaveBeenCalled();
    expect(naviguer).toHaveBeenCalledWith('/');
  });

  it("affiche le message de l'API quand le débrief est vide", async () => {
    await ouvrir();

    bouton('Enregistrer le débrief').click();
    http.expectOne('/api/debriefs').flush({ code: 'Debrief.Empty' }, { status: 400, statusText: 'Bad Request' });
    await fixture.whenStable();

    expect(element().querySelector('.message-erreur')?.textContent).toBe('Note au moins un critère ou écris un point clé à retenir');
    expect(naviguer).not.toHaveBeenCalled();
  });

  it('ignore le débrief et revient aux statistiques', async () => {
    await ouvrir();

    bouton('Ignorer').click();
    http.expectOne({ method: 'DELETE', url: '/api/live-game/note-prompt' }).flush(null);

    expect(naviguer).toHaveBeenCalledWith('/');
  });

  it('ne propose plus de saisie quand le débrief est déjà enregistré', async () => {
    await ouvrir({ ...DEBRIEF, isSaved: true });

    expect(element().querySelector('textarea')).toBeNull();
    expect(element().textContent).toContain('Débrief enregistré');
  });
});
