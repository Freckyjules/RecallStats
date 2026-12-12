import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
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

  it('propose la mise à jour, sauf pendant une partie', async () => {
    const fixture = TestBed.createComponent(App);
    const element = fixture.nativeElement as HTMLElement;
    TestBed.inject(MiseAJour).version.set('0.1.2');
    await fixture.whenStable();
    expect(element.querySelector('app-bandeau-mise-a-jour')?.textContent).toContain('0.1.2');

    TestBed.inject(SuiviPartie).partie.set({ status: 'InGame' } as LiveGame);
    await fixture.whenStable();

    expect(element.querySelector('app-bandeau-mise-a-jour')).toBeNull();
  });
});
