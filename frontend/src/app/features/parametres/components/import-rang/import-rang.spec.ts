import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { CompteAffiche } from '../../../../core/compte/compte-affiche';
import { ImportedRank, PontPc } from '../../../../core/partie/jeu-local';
import { ImportRang } from './import-rang';

const RANG: ImportedRank = { queue: 'SoloDuo', tier: 'GOLD', division: 'II', leaguePoints: 45, recordedAt: '2026-11-01T12:00:00.000Z' };

describe('ImportRang', () => {
  const lire = vi.fn<PontPc['readRankHistory']>();

  beforeEach(() => {
    lire.mockReset();
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
  });
  afterEach(() => delete window.recallStats);

  const ouvrir = async (pont: boolean) => {
    window.recallStats = pont ? ({ readRankHistory: lire } as Partial<PontPc> as PontPc) : undefined;
    TestBed.inject(CompteAffiche).choisir({ riotId: 'Zephyr#EUW', region: 'EUW' });
    const fixture = TestBed.createComponent(ImportRang);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    return { fixture, element, bouton: () => element.querySelector('button')! };
  };

  it('envoie à l’API les rangs lus et annonce le bilan', async () => {
    lire.mockResolvedValue({ status: 'read', points: [RANG] });
    const { fixture, element, bouton } = await ouvrir(true);

    bouton().click();
    await Promise.resolve();
    const requete = TestBed.inject(HttpTestingController).expectOne('/api/rank-history/import');
    requete.flush({ added: 1, ignored: 0 });
    await fixture.whenStable();

    expect(lire).toHaveBeenCalledWith({ riotId: 'Zephyr#EUW', region: 'EUW' });
    expect(requete.request.body).toEqual({ points: [RANG] });
    expect(element.textContent).toContain('Relevés importés : 1');
  });

  it('n’envoie rien quand la fenêtre est fermée', async () => {
    lire.mockResolvedValue({ status: 'cancelled' });
    const { fixture, element, bouton } = await ouvrir(true);

    bouton().click();
    await fixture.whenStable();

    TestBed.inject(HttpTestingController).expectNone('/api/rank-history/import');
    expect(element.textContent).toContain('Import annulé');
  });

  it('signale un profil introuvable', async () => {
    lire.mockResolvedValue({ status: 'not-found' });
    const { fixture, element, bouton } = await ouvrir(true);

    bouton().click();
    await fixture.whenStable();

    expect(element.querySelector('[role=alert]')!.textContent).toContain('pas été trouvé');
  });

  it('renvoie vers l’application PC dans un navigateur', async () => {
    const { element } = await ouvrir(false);

    expect(element.querySelector('button')).toBeNull();
    expect(element.textContent).toContain("depuis l'application PC");
  });
});
