import { TestBed } from '@angular/core/testing';
import { PontPc, UpdateCheck } from '../partie/jeu-local';
import { DELAI_VERIFICATION_MS, DUREE_RESULTAT_MS, MiseAJour } from './mise-a-jour';

describe('MiseAJour', () => {
  let readyUpdate: ReturnType<typeof vi.fn<() => Promise<string | null>>>;
  let installUpdate: ReturnType<typeof vi.fn<() => Promise<void>>>;

  let checkUpdate: ReturnType<typeof vi.fn<() => Promise<UpdateCheck>>>;
  let finishUpdateDownload: ReturnType<typeof vi.fn<() => Promise<UpdateCheck>>>;

  beforeEach(() => {
    vi.useFakeTimers();
    readyUpdate = vi.fn(() => Promise.resolve(null));
    installUpdate = vi.fn(() => Promise.resolve());
    checkUpdate = vi.fn(() => Promise.resolve<UpdateCheck>({ status: 'up-to-date', version: '0.1.1' }));
    finishUpdateDownload = vi.fn(() => Promise.resolve<UpdateCheck>({ status: 'ready', version: '0.1.2' }));
  });

  afterEach(() => {
    vi.useRealTimers();
    delete window.recallStats;
  });

  const ouvrir = () => {
    const pont: Partial<PontPc> = { readGame: () => Promise.resolve(null), checkUpdate, finishUpdateDownload, readyUpdate, installUpdate };
    window.recallStats = pont as PontPc;
    return TestBed.inject(MiseAJour);
  };

  it('annonce une version dès que l’application PC l’a téléchargée', async () => {
    const maj = ouvrir();
    await maj.demarrer();
    expect(maj.version()).toBeNull();

    readyUpdate.mockResolvedValue('0.1.2');
    await vi.advanceTimersByTimeAsync(DELAI_VERIFICATION_MS);

    expect(maj.version()).toBe('0.1.2');
    maj.installer();
    expect(installUpdate).toHaveBeenCalledOnce();
    maj.arreter();
  });

  it('continue de vérifier quand l’application PC ne répond pas', async () => {
    readyUpdate.mockRejectedValueOnce(new Error('pont fermé'));
    const maj = ouvrir();
    await maj.demarrer();
    expect(maj.version()).toBeNull();

    await vi.advanceTimersByTimeAsync(DELAI_VERIFICATION_MS);

    expect(readyUpdate).toHaveBeenCalledTimes(2);
    maj.arreter();
  });

  it('dit que l’application est à jour, puis efface le résultat', async () => {
    const maj = ouvrir();

    await maj.chercher();
    expect(maj.recherche()).toEqual({ status: 'up-to-date', version: '0.1.1' });
    expect(finishUpdateDownload).not.toHaveBeenCalled();

    await vi.advanceTimersByTimeAsync(DUREE_RESULTAT_MS);
    expect(maj.recherche()).toBeNull();
    maj.arreter();
  });

  it('suit le téléchargement, puis propose la version sans attendre', async () => {
    let terminer!: (resultat: UpdateCheck) => void;
    checkUpdate.mockResolvedValue({ status: 'downloading', version: '0.1.2' });
    finishUpdateDownload.mockReturnValue(new Promise((resolve) => (terminer = resolve)));
    const maj = ouvrir();

    const recherche = maj.chercher();
    await vi.advanceTimersByTimeAsync(0);
    expect(maj.recherche()).toEqual({ status: 'downloading', version: '0.1.2' });

    // Un second clic ne relance rien.
    await maj.chercher();
    expect(checkUpdate).toHaveBeenCalledOnce();

    readyUpdate.mockResolvedValue('0.1.2');
    terminer({ status: 'ready', version: '0.1.2' });
    await recherche;

    expect(maj.recherche()).toEqual({ status: 'ready', version: '0.1.2' });
    expect(maj.version()).toBe('0.1.2');
    maj.arreter();
  });

  it('signale l’échec quand l’application PC ne répond pas', async () => {
    checkUpdate.mockRejectedValue(new Error('pont fermé'));
    const maj = ouvrir();

    await maj.chercher();

    expect(maj.recherche()).toEqual({ status: 'failed' });
    maj.arreter();
  });

  it('ne fait rien dans un navigateur', async () => {
    const maj = TestBed.inject(MiseAJour);

    await maj.demarrer();
    await maj.chercher();
    maj.installer();

    expect(maj.disponible).toBe(false);
    expect(maj.recherche()).toBeNull();
    expect(maj.version()).toBeNull();
    expect(vi.getTimerCount()).toBe(0);
  });
});
