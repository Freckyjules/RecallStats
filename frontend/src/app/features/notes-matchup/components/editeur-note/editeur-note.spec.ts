import { ComponentFixture, TestBed } from '@angular/core/testing';
import { EditeurNote } from './editeur-note';

describe('EditeurNote', () => {
  let fixture: ComponentFixture<EditeurNote>;
  let valides: string[];
  const element = () => fixture.nativeElement as HTMLElement;

  async function ecrire(texte: string): Promise<void> {
    const zone = element().querySelector('textarea')!;
    zone.value = texte;
    zone.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  }

  const envoyer = () => element().querySelector('form')!.dispatchEvent(new Event('submit'));

  beforeEach(async () => {
    fixture = TestBed.createComponent(EditeurNote);
    valides = [];
    fixture.componentInstance.valider.subscribe((t) => valides.push(t));
    await fixture.whenStable();
  });

  it('compte les caractères et empêche de dépasser 500', async () => {
    await ecrire('a'.repeat(120));
    expect(element().querySelector('.compteur')?.textContent).toBe('120 / 500');

    await ecrire('a'.repeat(510));

    expect(element().querySelector('.compteur')?.textContent).toBe('500 / 500');
    expect(element().querySelector('textarea')!.value.length).toBe(500);
  });

  it("n'envoie pas une note vide", async () => {
    await ecrire('   ');
    envoyer();

    expect(valides).toEqual([]);
  });

  it("retient la note tant que Riot n'a pas publié la partie", async () => {
    fixture.componentRef.setInput('attente', 'En attente');
    await ecrire('Garder le flash');
    envoyer();
    expect(valides).toEqual([]);

    fixture.componentRef.setInput('attente', null);
    await fixture.whenStable();
    envoyer();

    expect(valides).toEqual(['Garder le flash']);
  });
});
