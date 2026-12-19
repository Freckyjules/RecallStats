import { test } from 'node:test';
import assert from 'node:assert/strict';
import { isImportPlayer, isRankSiteUrl, profileUrl, readRanks } from './rank-import';

function graph(number: number, lp: object, ranks: object): string {
  return `const lpData = ${JSON.stringify(lp)};\r\nconst rankData = ${JSON.stringify(ranks)}; // rangs\r\nplot('#graphDD${number}');`;
}

test('les deux graphiques donnent la Solo/Duo et la Flex', () => {
  const scripts = [
    graph(1, { '1797624807504': 18 }, { '1797624807504': { slug: 'emerald', rankStr: 'I' } }),
    graph(2, { '1792784010241': 25 }, { '1792784010241': { slug: 'iron', rankStr: 'II' } }),
  ];

  assert.deepEqual(readRanks(scripts), [
    { queue: 'SoloDuo', tier: 'EMERALD', division: 'I', leaguePoints: 18, recordedAt: new Date(1797624807504).toISOString() },
    { queue: 'Flex', tier: 'IRON', division: 'II', leaguePoints: 25, recordedAt: new Date(1792784010241).toISOString() },
  ]);
});

test('un palier inconnu ou un point sans rang est laissé de côté', () => {
  const script = graph(1, { '1000': 10, '2000': 20 }, { '1000': { slug: 'all', rankStr: 'IV' } });

  assert.deepEqual(readRanks([script]), []);
});

test('une page sans données, comme une vérification du site, ne donne rien', () => {
  assert.deepEqual(readRanks(['window.challenge = 1;', 'const lpData = pas du json;\n']), []);
});

test("l'adresse du profil reprend le serveur et le Riot ID", () => {
  assert.equal(profileUrl({ riotId: 'Jean Michel#EUW', region: 'EUW' }), 'https://www.leagueofgraphs.com/fr/summoner/euw/Jean+Michel-EUW');
});

test('un joueur mal formé est refusé', () => {
  assert.equal(isImportPlayer({ riotId: 'a/../b#EUW', region: 'EUW' }), false);
  assert.equal(isImportPlayer({ riotId: 'Zephyr#EUW', region: 'euw.evil' }), false);
  assert.equal(isImportPlayer({ riotId: 'Zephyr#EUW', region: 'EUW' }), true);
});

test('seul le site des rangs est accepté dans la fenêtre', () => {
  assert.equal(isRankSiteUrl('https://www.leagueofgraphs.com/fr/summoner/euw/x-EUW'), true);
  assert.equal(isRankSiteUrl('https://www.leagueofgraphs.com.evil.test/'), false);
});
