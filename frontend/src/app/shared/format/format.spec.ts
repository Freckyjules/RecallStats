import { formaterPourcentage, ilYA } from './format';

describe('formaterPourcentage', () => {
  it.each([
    [60, '60,0 %'],
    [66.7, '66,7 %'],
    [100, '100,0 %'],
  ])('écrit %s comme « %s »', (valeur, attendu) => {
    expect(formaterPourcentage(valeur)).toBe(attendu);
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
