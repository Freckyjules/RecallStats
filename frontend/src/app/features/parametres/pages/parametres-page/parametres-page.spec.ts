import { TestBed } from '@angular/core/testing';
import { PontPc, WindowSettings } from '../../../../core/partie/jeu-local';
import { ParametresPage } from './parametres-page';

const REGLAGES: WindowSettings = {
  screens: [
    { id: 1, label: 'LG', bounds: { x: 0, y: 0, width: 1920, height: 1080 }, isPrimary: true },
    { id: 2, label: '', bounds: { x: -1920, y: 0, width: 1920, height: 1080 }, isPrimary: false },
  ],
  screenId: 1,
  mode: 'windowed',
};

describe('ParametresPage', () => {
  const enregistrer = vi.fn<PontPc['saveWindowSettings']>();

  beforeEach(() => {
    enregistrer.mockReset();
  });
  afterEach(() => delete window.recallStats);

  const ouvrir = async (pont?: Partial<PontPc>) => {
    window.recallStats = pont as PontPc | undefined;
    const fixture = TestBed.createComponent(ParametresPage);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    const bouton = (texte: string) => [...element.querySelectorAll('button')].find((b) => b.textContent!.includes(texte))!;
    return { fixture, element, bouton };
  };
  const pont = { readWindowSettings: () => Promise.resolve(REGLAGES), saveWindowSettings: enregistrer };

  it('montre les écrans à leur place, avec le choix en cours', async () => {
    const { bouton } = await ouvrir(pont);

    expect(bouton('Écran 1').getAttribute('aria-pressed')).toBe('true');
    expect(bouton('Écran 1').style.left).toBe('50%');
    expect(bouton('Écran 2').style.left).toBe('0%');
    expect(bouton('Fenêtré').getAttribute('aria-pressed')).toBe('true');
  });

  it('enregistre l’écran choisi sans changer l’affichage', async () => {
    enregistrer.mockResolvedValue({ ...REGLAGES, screenId: 2 });
    const { fixture, bouton } = await ouvrir(pont);

    bouton('Écran 2').click();
    await fixture.whenStable();

    expect(enregistrer).toHaveBeenCalledWith({ screenId: 2, mode: 'windowed' });
    expect(bouton('Écran 2').getAttribute('aria-pressed')).toBe('true');
  });

  it('enregistre l’affichage choisi sans changer d’écran', async () => {
    enregistrer.mockResolvedValue({ ...REGLAGES, mode: 'fullscreen' });
    const { fixture, element, bouton } = await ouvrir(pont);

    bouton('Plein écran').click();
    await fixture.whenStable();

    expect(enregistrer).toHaveBeenCalledWith({ screenId: 1, mode: 'fullscreen' });
    expect(element.textContent).toContain('F11');
  });

  it('signale un enregistrement impossible et garde l’ancien choix', async () => {
    enregistrer.mockRejectedValue(new Error('disque plein'));
    const { fixture, element, bouton } = await ouvrir(pont);

    bouton('Agrandi').click();
    await fixture.whenStable();

    expect(element.querySelector('[role=alert]')).not.toBeNull();
    expect(bouton('Fenêtré').getAttribute('aria-pressed')).toBe('true');
  });

  it('renvoie vers l’application PC dans un navigateur', async () => {
    const { element } = await ouvrir();

    expect(element.textContent).toContain("dans l'application PC");
    expect(element.querySelector('button')).toBeNull();
  });
});
