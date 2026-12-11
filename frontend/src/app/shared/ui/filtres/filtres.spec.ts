import { TestBed } from '@angular/core/testing';
import { Filtres } from './filtres';

describe('Filtres', () => {
  it("marque l'option active et émet le choix", async () => {
    const fixture = TestBed.createComponent(Filtres<string>);
    fixture.componentRef.setInput('options', [
      { valeur: 'a', libelle: 'Option A' },
      { valeur: 'b', libelle: 'Option B' },
    ]);
    fixture.componentRef.setInput('valeur', 'a');
    fixture.componentRef.setInput('nom', 'Test');
    const choix: string[] = [];
    fixture.componentInstance.choisir.subscribe((v) => choix.push(v));
    await fixture.whenStable();

    const boutons = (fixture.nativeElement as HTMLElement).querySelectorAll('button');
    expect(boutons[0].getAttribute('aria-pressed')).toBe('true');
    boutons[1].click();
    expect(choix).toEqual(['b']);
  });
});
