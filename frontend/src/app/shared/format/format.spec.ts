import { formaterDuree, formaterLp, formaterPourcentage, ilYA, ilYAPrecis } from './format';

describe('formaterPourcentage', () => {
  it.each([
    [60, '60,0 %'],
    [66.7, '66,7 %'],
    [100, '100,0 %'],
  ])('écrit %s comme « %s »', (valeur, attendu) => {
    expect(formaterPourcentage(valeur)).toBe(attendu);
  });
});

describe('formaterDuree', () => {
  it('écrit les minutes et les secondes comme un chronomètre', () => {
    expect(formaterDuree(1764)).toBe('29:24');
    expect(formaterDuree(1744)).toBe('29:04');
  });
});

describe('formaterLp', () => {
  it.each([
    [20, '+20 LP'],
    [-21, '−21 LP'],
    [0, '0 LP'],
  ])('écrit %s comme « %s »', (changement, attendu) => {
    expect(formaterLp(changement)).toBe(attendu);
  });
});

describe('ilYA', () => {
  const maintenant = new Date('2026-12-11T20:00:00Z');

  it.each([
    ['2026-12-11T19:59:40Z', "à l'instant"],
    ['2026-12-11T19:55:00Z', 'il y a 5 min'],
    ['2026-12-11T18:00:00Z', 'il y a 2 h'],
    ['2026-12-08T20:00:00Z', 'il y a 3 j'],
  ])('décrit %s comme « %s »', (moment, attendu) => {
    expect(ilYA(new Date(moment), maintenant)).toBe(attendu);
  });
});

describe('ilYAPrecis', () => {
  const maintenant = new Date('2026-12-11T20:00:00Z');

  it.each([
    ['2026-12-11T19:55:00Z', 'il y a 5 min'],
    ['2026-12-11T07:55:00Z', 'il y a 12 h - 05 min'],
    ['2026-12-10T17:30:00Z', 'il y a 26 h - 30 min'],
    ['2026-12-08T20:00:00Z', 'il y a 3 j'],
  ])('décrit %s comme « %s »', (moment, attendu) => {
    expect(ilYAPrecis(new Date(moment), maintenant)).toBe(attendu);
  });
});
