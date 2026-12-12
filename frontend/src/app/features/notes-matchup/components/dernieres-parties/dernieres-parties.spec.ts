import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { SuiviPartie } from '../../../../core/partie/suivi-partie';
import { RecentGame } from '../../models/note';
import { DernieresParties } from './dernieres-parties';

const PARTIE: RecentGame = {
  matchId: 'EUW1_1',
  date: '2026-12-10',
  queueLabel: 'Solo/Duo',
  champion: { id: 'Ahri', name: 'Ahri', imageUrl: '' },
  opponent: { id: 'Zed', name: 'Zed', imageUrl: '' },
  role: 'Mid',
  roleLabel: 'Mid',
  win: true,
  note: null,
};

describe('DernieresParties', () => {
  it("écrit une note sur une partie de la liste, puis l'affiche", async () => {
    TestBed.configureTestingModule({ imports: [DernieresParties], providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(DernieresParties);
    const element = fixture.nativeElement as HTMLElement;
    const liste = () => http.expectOne('/api/matchup-notes/recent-games');
    fixture.detectChanges();
    liste().flush([PARTIE]);
    await fixture.whenStable();
    expect(element.textContent).toContain('10/12/2026 · Solo/Duo · Mid');

    element.querySelector<HTMLButtonElement>('.partie button')!.click();
    await fixture.whenStable();
    const zone = element.querySelector('textarea')!;
    zone.value = 'Il all-in au niveau 6';
    zone.dispatchEvent(new Event('input'));
    element.querySelector('form')!.dispatchEvent(new Event('submit'));
    const envoi = http.expectOne({ method: 'POST', url: '/api/matchup-notes' });
    expect(envoi.request.body).toEqual({ matchId: 'EUW1_1', opponentId: 'Zed', text: 'Il all-in au niveau 6' });
    const note = { id: 1, heading: '10/12/2026 · Victoire', win: true, text: 'Il all-in au niveau 6' };
    envoi.flush(note);
    liste().flush([{ ...PARTIE, note }]);
    await fixture.whenStable();

    expect(element.textContent).toContain('10/12/2026 · Victoire');
    expect(element.textContent).toContain('Voir la note');
    TestBed.inject(SuiviPartie).arreter();
  });
});
