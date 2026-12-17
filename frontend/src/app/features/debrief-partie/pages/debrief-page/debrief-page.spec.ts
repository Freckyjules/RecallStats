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
  savedRatings: null,
  criteria: [
    { key: 'earlyLane', group: 'Phase de lane', label: 'Début de lane', hint: 'Niveaux 1 à 3', suggestion: null, reason: null },
    { key: 'allIn', group: 'Combat', label: 'Engagements', hint: null, suggestion: null, reason: null },
    { key: 'enjoyment', group: 'Ressenti', label: 'Plaisir de jeu', hint: null, suggestion: null, reason: null },
  ],
  history: { count: 0, wins: 0, losses: 0, averages: [] },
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

  it('envoie les critères notés, 0 compris, et laisse les autres non notés', async () => {
    await ouvrir();
    const groupes = [...element().querySelectorAll('.groupe')].map((g) => g.textContent?.trim());
    expect(groupes).toEqual(['Phase de lane', 'Combat', 'Ressenti']);

    element().querySelector<HTMLButtonElement>('[aria-label="Début de lane : 0 sur 5"]')!.click();
    element().querySelector<HTMLButtonElement>('[aria-label="Engagements : 4 sur 5"]')!.click();
    element().querySelector<HTMLButtonElement>('[aria-label="Plaisir de jeu : 2 sur 5"]')!.click();
    await fixture.whenStable();
    element().querySelector<HTMLButtonElement>('[aria-label="Effacer la note de Plaisir de jeu"]')!.click();
    await fixture.whenStable();

    const valeurs = [...element().querySelectorAll('.valeur')].map((v) => v.textContent?.replace('×', '').trim());
    expect(valeurs).toEqual(['0 / 5', '4 / 5', 'Non noté']);
    bouton('Enregistrer le débrief').click();
    const envoi = http.expectOne('/api/debriefs');
    expect(envoi.request.body.ratings).toEqual({ ...notesVides(), earlyLane: 0, allIn: 4 });
    envoi.flush(null);
  });

  it('part des notes proposées, en barres claires avec leur raison, et les garde à l\'enregistrement', async () => {
    const criteria = DEBRIEF.criteria.map((c) => (c.key === 'allIn' ? { ...c, suggestion: 4, reason: '2 kills et 1 mort en un contre un' } : c));
    await ouvrir({ ...DEBRIEF, criteria });

    const engagements = element().querySelectorAll('.critere')[1];
    expect(engagements.querySelector('.valeur')?.textContent?.replace('×', '').trim()).toBe('4 / 5');
    expect(engagements.querySelector('.barres')?.classList).toContain('suggeree');
    expect(engagements.querySelector('.raison')?.textContent).toBe('2 kills et 1 mort en un contre un');

    bouton('Enregistrer le débrief').click();
    const envoi = http.expectOne('/api/debriefs');
    expect(envoi.request.body.ratings.allIn).toBe(4);
    envoi.flush(null);
  });

  it('remplace une note proposée au clic : la barre devient pleine', async () => {
    const criteria = DEBRIEF.criteria.map((c) => (c.key === 'allIn' ? { ...c, suggestion: 4, reason: 'raison' } : c));
    await ouvrir({ ...DEBRIEF, criteria });

    element().querySelector<HTMLButtonElement>('[aria-label="Engagements : 2 sur 5"]')!.click();
    await fixture.whenStable();

    const engagements = element().querySelectorAll('.critere')[1];
    expect(engagements.querySelector('.barres')?.classList).not.toContain('suggeree');
    expect(engagements.querySelector('.valeur')?.textContent?.replace('×', '').trim()).toBe('2 / 5');
  });

  it("affiche les moyennes du matchup, « -- » pour un critère jamais noté", async () => {
    const history = {
      count: 3,
      wins: 2,
      losses: 1,
      averages: [
        { key: 'allIn' as const, label: 'Engagements', average: 3 },
        { key: 'scaling' as const, label: 'Scaling', average: null },
      ],
    };
    await ouvrir({ ...DEBRIEF, history });

    const carte = element().querySelector('app-historique-matchup')!;
    expect(carte.textContent).toContain('3 débriefs · 2 victoires · 1 défaite');
    expect([...carte.querySelectorAll('.valeur')].map((v) => v.textContent?.trim())).toEqual(['3,0', '--']);
  });

  it('annonce le premier débrief du matchup', async () => {
    await ouvrir();

    expect(element().querySelector('app-historique-matchup')?.textContent).toContain('Premier débrief sur ce matchup');
  });

  it('relit les débriefs précédents : en-tête, point clé et plaisir de jeu seulement quand il est noté', async () => {
    const previous = [
      { matchId: 'EUW1_9', gameEndAt: '2026-12-12T12:00:00Z', win: true, score: '7 / 3 / 9', keyPoint: "Attendre la 6 pour l'all-in", ratings: { ...notesVides(), enjoyment: 4 } },
      { matchId: 'EUW1_8', gameEndAt: '2026-11-28T12:00:00Z', win: false, score: '2 / 8 / 4', keyPoint: null, ratings: notesVides() },
    ];
    await ouvrir({ ...DEBRIEF, previous });

    const lignes = [...element().querySelectorAll('app-debriefs-precedents li')];
    expect(lignes.map((l) => l.querySelector('.entete')?.textContent?.replace(/\s+/g, ' ').trim())).toEqual(['12/12 · Victoire · 7 / 3 / 9', '28/11 · Défaite · 2 / 8 / 4']);
    expect(lignes[0].querySelector('.plaisir')?.textContent?.replace(/\s+/g, ' ').trim()).toBe('Plaisir de jeu 4 / 5');
    expect(lignes[1].querySelector('.plaisir')).toBeNull();
    expect(lignes[1].querySelector('.point-cle')).toBeNull();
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
