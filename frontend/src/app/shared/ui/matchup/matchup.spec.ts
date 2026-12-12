import { TestBed } from '@angular/core/testing';
import { Matchup, MatchupAffiche, texteHistorique } from './matchup';

const MATCHUP: MatchupAffiche = {
  champion: { name: 'Ahri', imageUrl: '' },
  opponent: { name: 'Zed', imageUrl: '' },
  roleLabel: 'Mid',
  games: 5,
  winRate: 60,
};

describe('Matchup', () => {
  it.each([
    [5, 60, 'Mon historique : 5 parties, 60,0 %'],
    [1, 100, 'Mon historique : 1 partie, 100,0 %'],
    [0, 0, 'Premier matchup contre Zed'],
  ])('décrit un historique de %i partie(s)', (games, winRate, attendu) => {
    expect(texteHistorique({ ...MATCHUP, games, winRate })).toBe(attendu);
  });

  it('affiche le nom du matchup et le rôle', async () => {
    const fixture = TestBed.createComponent(Matchup);
    fixture.componentRef.setInput('matchup', MATCHUP);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('h1')?.textContent).toBe('Ahri vs Zed');
    expect(element.textContent).toContain('Mid');
  });
});
