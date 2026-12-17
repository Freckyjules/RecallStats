import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { MiseAJour } from './core/mise-a-jour/mise-a-jour';
import { LiveGame } from './core/partie/live-game';
import { SuiviPartie } from './core/partie/suivi-partie';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
  });

  it("affiche le nom de l'application dans l'en-tête", async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('app-en-tete')?.textContent).toContain('RecallStats');
  });

  it("propose la mise à jour dans l'en-tête, sauf pendant une partie", async () => {
    const installer = vi.fn();
    TestBed.overrideProvider(MiseAJour, {
      useValue: { disponible: true, version: signal('0.1.2'), recherche: signal(null), demarrer: async () => {}, arreter: () => {}, chercher: async () => {}, installer },
    });
    const fixture = TestBed.createComponent(App);
    const element = fixture.nativeElement as HTMLElement;
    const bouton = () => element.querySelector<HTMLButtonElement>('app-bouton-mise-a-jour button')!;
    await fixture.whenStable();
    expect(bouton().textContent).toContain('Version 0.1.2 prête · Redémarrer');
    bouton().click();
    expect(installer).toHaveBeenCalledOnce();

    TestBed.inject(SuiviPartie).partie.set({ status: 'InGame' } as LiveGame);
    await fixture.whenStable();

    expect(bouton().getAttribute('aria-label')).toBe('Vérifier les mises à jour');
  });
});
