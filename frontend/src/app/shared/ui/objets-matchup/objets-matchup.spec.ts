import { TestBed } from '@angular/core/testing';
import { MeilleursAffiches, ObjetsAffiches, ObjetsMatchup, SourceAffichee } from './objets-matchup';

const objet = (id: number, name: string) => ({ id, name, imageUrl: '' });
const VIDE: ObjetsAffiches = { games: 0, builds: [], fourth: [], fifth: [], boots: [] };

describe('ObjetsMatchup', () => {
  async function afficher(objets: ObjetsAffiches, avancement = '', meilleurs: MeilleursAffiches | null = null, source: SourceAffichee = meilleurs ? 'specialistes' : 'mes-objets'): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(ObjetsMatchup);
    fixture.componentRef.setInput('objets', objets);
    fixture.componentRef.setInput('avancement', avancement);
    fixture.componentRef.setInput('meilleurs', meilleurs);
    fixture.componentRef.setInput('source', source);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it("montre l'enchaînement dans l'ordre, et seulement les places connues", async () => {
    const element = await afficher({
      ...VIDE,
      games: 23,
      builds: [{ items: [objet(1, 'Liandry'), objet(2, 'Rylai'), objet(3, 'Créateur de failles')], pickRate: 62.5, winRate: 50, games: 15, isReliable: true }],
      boots: [{ item: objet(4, 'Coques en acier'), pickRate: 100, winRate: 54.5, games: 1, isReliable: false }],
    });

    expect([...element.querySelectorAll('.build .nom')].map((e) => e.textContent)).toEqual(['Liandry', 'Rylai', 'Créateur de failles']);
    expect(element.querySelector('.build')?.textContent).toContain('62,5 %');
    expect(element.querySelector('.build')?.textContent).toContain('50,0 % de victoires');
    expect(element.querySelector('.build')?.textContent).toContain('15 parties');
    expect(element.textContent).toContain('Sur 23 parties');
    expect([...element.querySelectorAll('section')].map((e) => e.getAttribute('aria-label'))).toEqual(['Chaussures']);
  });

  it("montre l'objet de départ en premier, avec sa part et ses victoires", async () => {
    const element = await afficher({
      ...VIDE,
      games: 10,
      starters: [
        { item: objet(1056, 'Anneau de Doran'), pickRate: 60, winRate: 66.7, games: 6, isReliable: false },
        { item: objet(3802, 'Chapitre perdu'), pickRate: 40, winRate: 25, games: 4, isReliable: false },
      ],
    });

    const depart = element.querySelector('[aria-label="Objet de départ"]')!;
    expect(element.querySelector('h3')?.textContent).toBe('Objet de départ');
    expect([...depart.querySelectorAll('.nom')].map((n) => n.textContent)).toEqual(['Anneau de Doran', 'Chapitre perdu']);
  });

  it('met en avant les objets qui reposent sur assez de parties, et dit pourquoi', async () => {
    const choix = (id: number, games: number, isReliable: boolean) => ({ item: objet(id, `Objet ${id}`), pickRate: 50, winRate: 50, games, isReliable });
    const element = await afficher({ ...VIDE, games: 12, boots: [choix(1, 11, true), choix(2, 1, false)] });

    const lignes = [...element.querySelectorAll('section li')];
    expect(lignes.map((l) => l.classList.contains('fiable'))).toEqual([true, false]);
    expect(lignes[1].textContent).toContain('1 partie');
    expect(element.textContent).toContain('En violet : au moins 10 parties');
  });

  it('prévient quand aucun objet ne repose sur assez de parties', async () => {
    const element = await afficher({ ...VIDE, games: 3, boots: [{ item: objet(1, 'Bottes'), pickRate: 100, winRate: 50, games: 3, isReliable: false }] });

    expect(element.querySelector('li.fiable')).toBeNull();
    expect(element.textContent).toContain('Moins de 10 parties pour chaque objet');
    expect(element.textContent).not.toContain('En violet');
  });

  it("dit qu'aucun objet n'est connu, et où en est la lecture", async () => {
    const element = await afficher(VIDE, 'Lecture des objets : 120 / 640');

    expect(element.textContent).toContain('Aucun objet connu sur ce matchup');
    expect(element.textContent).toContain('Lecture des objets : 120 / 640');
  });

  it('montre les objets des meilleurs joueurs à la place des miens, avec leur compteur', async () => {
    const boots = (name: string) => [{ item: objet(1, name), pickRate: 100, winRate: 50, games: 12, isReliable: true }];
    const element = await afficher({ ...VIDE, games: 9, boots: boots('Coques en acier') }, 'Lecture des objets : 1 / 2', {
      objets: { ...VIDE, games: 5, boots: boots('Sandales de Mercure') },
      compteur: '5 parties trouvées, recherche en cours',
      avancement: '',
    });

    expect(element.textContent).toContain('Sandales de Mercure');
    expect(element.textContent).toContain('5 parties trouvées, recherche en cours');
    expect(element.textContent).not.toContain('Coques en acier');
    expect(element.textContent).not.toContain('Sur 9 parties');
    expect(element.textContent).not.toContain('Lecture des objets');
    expect(element.querySelector('[aria-pressed="true"]')?.textContent).toContain('Spécialistes');
  });

  it("dit qu'aucune partie des meilleurs joueurs n'est connue", async () => {
    const element = await afficher({ ...VIDE, games: 9 }, '', { objets: VIDE, compteur: '', avancement: '' });

    expect(element.textContent).toContain('Aucune partie des meilleurs joueurs sur ce matchup');
  });

  it('transmet le choix du joueur', async () => {
    const fixture = TestBed.createComponent(ObjetsMatchup);
    fixture.componentRef.setInput('objets', VIDE);
    const choix: SourceAffichee[] = [];
    fixture.componentInstance.choisirSource.subscribe((c) => choix.push(c));
    await fixture.whenStable();
    const boutons = [...(fixture.nativeElement as HTMLElement).querySelectorAll('button')];

    boutons.find((b) => b.textContent?.includes('Master +'))!.click();

    expect(boutons.map((b) => b.textContent?.trim())).toEqual(['Mes objets', 'Spécialistes', 'Master +']);
    expect(choix).toEqual(['master']);
  });

  it('montre la barre de lecture des parties Master +, et son avancement sous la barre', async () => {
    const element = await afficher(VIDE, '', { objets: { ...VIDE, games: 40 }, compteur: '40 parties trouvées, recherche en cours', avancement: 'Lecture des parties Master + : 35 %', progression: 35 }, 'master');

    expect(element.querySelector('[role="progressbar"]')?.getAttribute('aria-valuenow')).toBe('35');
    expect(element.querySelector('.lecture')?.textContent).toContain('Lecture des parties Master + : 35 %');
    expect(element.textContent?.match(/Lecture des parties Master \+/g)).toHaveLength(1);
  });

  it("n'affiche pas de barre quand aucune longue lecture n'est en cours", async () => {
    const element = await afficher(VIDE, '', { objets: VIDE, compteur: '', avancement: '' });

    expect(element.querySelector('[role="progressbar"]')).toBeNull();
  });
});
