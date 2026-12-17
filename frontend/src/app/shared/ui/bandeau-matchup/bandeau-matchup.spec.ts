import { TestBed } from '@angular/core/testing';
import { BandeauMatchup, BilanMatchup } from './bandeau-matchup';

const MATCHUP: BilanMatchup = {
  champion: { name: 'Ahri', imageUrl: '' },
  opponent: { name: 'Zed', imageUrl: '' },
  roleLabel: 'Mid',
  games: 3,
  wins: 2,
  winRate: 66.67,
  averageKills: 6,
  averageDeaths: 3.33,
  averageAssists: 7,
  averageCreepScoreGapAt15: 5,
};

describe('BandeauMatchup', () => {
  async function afficher(matchup: BilanMatchup): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(BandeauMatchup);
    fixture.componentRef.setInput('matchup', matchup);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  // Les petits textes sont séparés par une marge et non par une espace : on compare sans les espaces.
  const chiffres = (element: HTMLElement) => [...element.querySelectorAll('dd')].map((d) => d.textContent?.replace(/\s+/g, ''));

  it('fait le bilan : parties, victoires, score moyen et écart de CS', async () => {
    const element = await afficher(MATCHUP);

    expect(element.querySelector('h1')?.textContent).toBe('Ahri contre Zed');
    expect(chiffres(element)).toEqual(['3parties', '67%2V·1D', '6,0/3,3/7,0', '+5à15min']);
  });

  it.each([
    [50, 'egalite'],
    [60, 'victoire'],
    [40, 'defaite'],
  ])('colore %s %% de victoires', async (taux, classe) => {
    const element = await afficher({ ...MATCHUP, winRate: taux });

    expect(element.querySelector('.taux')?.classList).toContain(classe);
  });

  it('remplace par « -- » ce qui manque', async () => {
    const element = await afficher({ ...MATCHUP, games: 0, wins: 0, winRate: 0, averageKills: null, averageCreepScoreGapAt15: null });

    expect(chiffres(element)).toEqual(['0partie', '--', '--', '--']);
  });
});
