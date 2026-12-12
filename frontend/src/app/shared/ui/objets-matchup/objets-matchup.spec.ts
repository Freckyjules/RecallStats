import { TestBed } from '@angular/core/testing';
import { ObjetsAffiches, ObjetsMatchup } from './objets-matchup';

const objet = (id: number, name: string) => ({ id, name, imageUrl: '' });
const VIDE: ObjetsAffiches = { games: 0, builds: [], fourth: [], fifth: [], boots: [] };

describe('ObjetsMatchup', () => {
  async function afficher(objets: ObjetsAffiches, avancement = ''): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(ObjetsMatchup);
    fixture.componentRef.setInput('objets', objets);
    fixture.componentRef.setInput('avancement', avancement);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it("montre l'enchaînement dans l'ordre, et seulement les places connues", async () => {
    const element = await afficher({
      ...VIDE,
      games: 23,
      builds: [{ items: [objet(1, 'Liandry'), objet(2, 'Rylai'), objet(3, 'Créateur de failles')], pickRate: 62.5, winRate: 50 }],
      boots: [{ item: objet(4, 'Coques en acier'), pickRate: 100, winRate: 54.5 }],
    });

    expect([...element.querySelectorAll('.build .nom')].map((e) => e.textContent)).toEqual(['Liandry', 'Rylai', 'Créateur de failles']);
    expect(element.querySelector('.build')?.textContent).toContain('62,5 %');
    expect(element.querySelector('.build')?.textContent).toContain('50,0 % de victoires');
    expect(element.textContent).toContain('Sur 23 parties');
    expect([...element.querySelectorAll('section')].map((e) => e.getAttribute('aria-label'))).toEqual(['Chaussures']);
  });

  it("dit qu'aucun objet n'est connu, et où en est la lecture", async () => {
    const element = await afficher(VIDE, 'Lecture des objets : 120 / 640');

    expect(element.textContent).toContain('Aucun objet connu sur ce matchup');
    expect(element.textContent).toContain('Lecture des objets : 120 / 640');
  });
});
