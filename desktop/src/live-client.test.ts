import assert from 'node:assert/strict';
import { test } from 'node:test';
import { readGame } from './live-client';

const PLAYERS = [
  { riotId: 'Zephyr#EUW', championName: 'Maître Yi', rawChampionName: 'game_character_displayname_MasterYi', team: 'ORDER', position: 'JUNGLE' },
  { riotId: 'Rival#EUW', championName: 'Zed', rawChampionName: 'game_character_displayname_Zed', team: 'CHAOS', position: '' },
];

const read = (game: unknown) => readGame(async () => JSON.stringify(game));

test('readGame lit le champion par son identifiant stable, et le rôle', async () => {
  const game = await read({ activePlayer: { riotId: 'zephyr#euw' }, allPlayers: PLAYERS, gameData: { gameMode: 'CLASSIC', gameTime: 61.5 } });

  assert.equal(game?.gameTimeSeconds, 61.5);
  assert.deepEqual(game?.players[0], { riotId: 'Zephyr#EUW', championId: 'MasterYi', team: 'ORDER', role: 'Jungle' });
});

test('readGame ne laisse sortir le Riot ID d’aucun autre joueur', async () => {
  const game = await read({ activePlayer: { riotId: 'Zephyr#EUW' }, allPlayers: PLAYERS, gameData: { gameMode: 'CLASSIC', gameTime: 1 } });

  assert.deepEqual(game?.players[1], { riotId: '', championId: 'Zed', team: 'CHAOS', role: null });
  assert.ok(!JSON.stringify(game).includes('Rival'));
});

test('readGame n’a pas de joueur actif en spectateur', async () => {
  const game = await read({ activePlayer: { error: 'Spectator mode' }, allPlayers: PLAYERS, gameData: { gameMode: 'CLASSIC' } });

  assert.equal(game?.activeRiotId, null);
});

test('readGame ramène à zéro le temps négatif du début de partie', async () => {
  const game = await read({ activePlayer: { riotId: 'Zephyr#EUW' }, allPlayers: PLAYERS, gameData: { gameMode: 'CLASSIC', gameTime: -2 } });

  assert.equal(game?.gameTimeSeconds, 0);
});

test('readGame ne renvoie rien si le jeu est fermé, en chargement ou illisible', async () => {
  assert.equal(await readGame(async () => null), null);
  assert.equal(await readGame(async () => '<html>'), null);
  assert.equal(await read({}), null);
});
