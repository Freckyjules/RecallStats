import { TestBed } from '@angular/core/testing';
import { DELAI_VERIFICATION_MS, MiseAJour } from './mise-a-jour';

describe('MiseAJour', () => {
  let readyUpdate: ReturnType<typeof vi.fn<() => Promise<string | null>>>;
  let installUpdate: ReturnType<typeof vi.fn<() => Promise<void>>>;

  beforeEach(() => {
    vi.useFakeTimers();
    readyUpdate = vi.fn(() => Promise.resolve(null));
    installUpdate = vi.fn(() => Promise.resolve());
  });

  afterEach(() => {
    vi.useRealTimers();
    delete window.recallStats;
  });

  const ouvrir = () => {
    window.recallStats = { readGame: () => Promise.resolve(null), readyUpdate, installUpdate };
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

  it('ne fait rien dans un navigateur', async () => {
    const maj = TestBed.inject(MiseAJour);

    await maj.demarrer();
    maj.installer();

    expect(maj.version()).toBeNull();
    expect(vi.getTimerCount()).toBe(0);
  });
});
