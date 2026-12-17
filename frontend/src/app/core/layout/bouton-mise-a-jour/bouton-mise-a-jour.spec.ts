import { TestBed } from '@angular/core/testing';
import { Recherche } from '../../mise-a-jour/mise-a-jour';
import { BoutonMiseAJour } from './bouton-mise-a-jour';

describe('BoutonMiseAJour', () => {
  const afficher = async (recherche: Recherche | null, enJeu = false, version: string | null = null) => {
    const fixture = TestBed.createComponent(BoutonMiseAJour);
    fixture.componentRef.setInput('recherche', recherche);
    fixture.componentRef.setInput('enJeu', enJeu);
    fixture.componentRef.setInput('version', version);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    return { fixture, bouton: element.querySelector('button')!, message: element.querySelector('[role=status]')!.textContent };
  };

  it('demande une recherche au clic', async () => {
    const { fixture, bouton, message } = await afficher(null);
    const chercher = vi.fn();
    fixture.componentInstance.chercher.subscribe(chercher);

    bouton.click();

    expect(chercher).toHaveBeenCalledOnce();
    expect(bouton.getAttribute('aria-label')).toBe('Vérifier les mises à jour');
    expect(message).toBe('');
  });

  it.each<[Recherche, string, boolean]>([
    [{ status: 'checking' }, 'Recherche…', true],
    [{ status: 'downloading', version: '0.1.2' }, 'Téléchargement de la version 0.1.2…', true],
    [{ status: 'ready', version: '0.1.2' }, 'Version 0.1.2 prête', false],
    [{ status: 'up-to-date', version: '0.1.1' }, 'RecallStats est à jour (0.1.1)', false],
    [{ status: 'failed' }, 'La recherche a échoué', false],
  ])('affiche %o', async (recherche, attendu, bloque) => {
    const { bouton, message } = await afficher(recherche);

    expect(message).toBe(attendu);
    expect(bouton.disabled).toBe(bloque);
  });

  it('annonce la version pour après la partie quand on joue', async () => {
    const { message } = await afficher({ status: 'ready', version: '0.1.2' }, true);

    expect(message).toBe('Version 0.1.2 prête, proposée après la partie');
  });

  it('devient le bouton qui redémarre quand une version est prête', async () => {
    const { fixture, bouton, message } = await afficher({ status: 'ready', version: '0.1.2' }, false, '0.1.2');
    const chercher = vi.fn();
    const redemarrer = vi.fn();
    fixture.componentInstance.chercher.subscribe(chercher);
    fixture.componentInstance.redemarrer.subscribe(redemarrer);

    bouton.click();

    expect(bouton.textContent).toContain('Version 0.1.2 prête · Redémarrer');
    expect(message).toBe('');
    expect(redemarrer).toHaveBeenCalledOnce();
    expect(chercher).not.toHaveBeenCalled();
  });
});
