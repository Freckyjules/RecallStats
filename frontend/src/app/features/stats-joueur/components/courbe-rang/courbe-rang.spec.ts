import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RankPoint } from '../../models/rank-history';
import { CourbeRang } from './courbe-rang';

function point(lp: number, score: number, changement: number | null, victoire: boolean): RankPoint {
  return {
    recordedAt: '2026-12-01T12:00:00Z',
    date: '2026-12-01',
    rankLabel: 'Or II',
    leaguePoints: lp,
    score,
    leaguePointsChange: changement,
    win: victoire,
    championName: 'Ahri',
    played: true,
  };
}

describe('CourbeRang', () => {
  let fixture: ComponentFixture<CourbeRang>;
  const element = () => fixture.nativeElement as HTMLElement;

  beforeEach(async () => {
    fixture = TestBed.createComponent(CourbeRang);
    fixture.componentRef.setInput('points', [point(45, 1445, null, true), point(63, 1463, 18, true), point(47, 1447, -16, false)]);
    fixture.componentRef.setInput('axe', [{ label: 'Or II', score: 1400 }]);
    await fixture.whenStable();
  });

  const hauteurs = () => element().querySelector('path.ligne')!.getAttribute('d')!.split(' ').map((p) => Number(p.split(',')[1]));
  const reperes = () => [...element().querySelectorAll('svg image')].map((i) => [i.parentElement!.nextElementSibling!.textContent, i.getAttribute('href')!.split('/').pop()]);

  it('grise une bande par jour joué, à son nom, une sur deux', async () => {
    fixture.componentRef.setInput('points', [
      point(45, 1445, null, true),
      point(63, 1463, 18, true),
      { ...point(47, 1447, -16, false), date: '2026-12-03' },
    ]);
    await fixture.whenStable();

    const noms = [...element().querySelectorAll('svg > text.texte-axe')].map((t) => t.textContent!.trim()).filter((t) => /^\D{3} \d/.test(t));
    expect(noms).toEqual(['mar 1', 'jeu 3']);
    expect(element().querySelectorAll('rect.bande').length).toBe(1);
  });

  it('passe aux mois quand les jours joués sont trop nombreux', async () => {
    const jours = Array.from({ length: 40 }, (_, i) => new Date(Date.UTC(2026, 0, 1 + i * 5)).toISOString().slice(0, 10));
    fixture.componentRef.setInput('points', jours.map((date, i) => ({ ...point(45, 1445 + i, null, true), date })));
    await fixture.whenStable();

    const noms = [...element().querySelectorAll('svg > text.texte-axe')].map((t) => t.textContent!.trim()).filter((t) => /^[a-zé]/.test(t));
    expect(noms).toEqual(['janv.', 'févr.', 'mars', 'avr.', 'mai', 'juin', 'juil.']);
  });

  it('donne à chaque jour la même largeur en affichage par jour, joué ou non', async () => {
    fixture.componentRef.setInput('points', [
      point(45, 1445, null, true),
      { ...point(63, 1463, 18, true), date: '2026-12-02' },
      { ...point(47, 1447, -16, false), date: '2026-12-05' },
    ]);
    fixture.componentRef.setInput('parJour', true);
    await fixture.whenStable();

    const abscisses = element().querySelector('path.ligne')!.getAttribute('d')!.split(' ').map((p) => Number(p.slice(1).split(',')[0]));
    const jour = (abscisses[2] - abscisses[0]) / 4;
    expect(abscisses[1] - abscisses[0]).toBeCloseTo(jour, 0);
    expect(element().querySelectorAll('rect.bande').length).toBe(3);
  });

  it('passe par chaque relevé, avec un seul rond sur le dernier', () => {
    expect(hauteurs().length).toBe(3);
    expect(element().querySelectorAll('circle.point').length).toBe(1);
  });

  it('monte quand le rang est meilleur', () => {
    const [premier, second] = hauteurs();

    expect(second).toBeLessThan(premier);
  });

  it('affiche les divisions et leur emblème quand la courbe reste dans un palier', () => {
    expect(reperes()).toEqual([['Or II', 'emblem-gold.png']]);
  });

  it('affiche les paliers et leur emblème quand la courbe en traverse plusieurs', async () => {
    fixture.componentRef.setInput('points', [point(0, 900, null, true), point(0, 2200, null, true)]);
    fixture.componentRef.setInput('axe', [{ label: 'Argent III', score: 900 }]);
    await fixture.whenStable();

    expect(reperes()).toEqual([['Argent', 'emblem-silver.png'], ['Or', 'emblem-gold.png'], ['Platine', 'emblem-platinum.png'], ['Émeraude', 'emblem-emerald.png']]);
  });

  it('prend la couleur du palier', () => {
    expect(element().querySelector('circle.point')!.getAttribute('fill')).toBe('#c08f2e');
  });

  it('affiche le détail du point choisi au clavier', async () => {
    const svg = element().querySelector('svg')!;
    svg.dispatchEvent(new FocusEvent('focus'));
    svg.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    await fixture.whenStable();

    const infobulle = element().querySelector('.infobulle')?.textContent ?? '';
    expect(infobulle).toContain('01/12/2026');
    expect(infobulle).toContain('Or II 63 LP');
    expect(infobulle).toContain('+18 LP');
    expect(infobulle).toContain('Victoire');
    expect(infobulle).toContain('Ahri');
  });

  it('signale un jour sans partie, resté au rang de la veille', async () => {
    fixture.componentRef.setInput('points', [
      point(45, 1445, null, true),
      { ...point(45, 1445, null, true), date: '2026-12-02', win: null, championName: null, played: false },
      { ...point(63, 1463, 18, true), date: '2026-12-03' },
    ]);
    fixture.componentRef.setInput('parJour', true);
    await fixture.whenStable();
    const svg = element().querySelector('svg')!;
    svg.dispatchEvent(new FocusEvent('focus'));
    svg.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowLeft' }));
    await fixture.whenStable();

    const infobulle = element().querySelector('.infobulle')?.textContent ?? '';
    expect(infobulle).toContain('Or II 45 LP');
    expect(infobulle).toContain('Pas de partie');
    expect(hauteurs()[0]).toBe(hauteurs()[1]);
  });
});
