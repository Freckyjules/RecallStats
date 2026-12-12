import assert from 'node:assert/strict';
import { mkdtemp, mkdir, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { after, before, test } from 'node:test';
import { createAppContent } from './app-content';

let directory: string;
let sent: { url: string; init: RequestInit }[] = [];
let content: (request: Request) => Promise<Response>;

before(async () => {
  directory = await mkdtemp(join(tmpdir(), 'recallstats-'));
  await mkdir(join(directory, 'front'));
  await writeFile(join(directory, 'front', 'index.html'), '<app-root></app-root>');
  await writeFile(join(directory, 'front', 'main.js'), 'ok');
  await writeFile(join(directory, 'secret.txt'), 'secret');
  content = createAppContent({
    frontDirectory: join(directory, 'front'),
    serverUrl: 'https://serveur.test',
    send: (url, init) => {
      sent.push({ url, init });
      return Promise.resolve(Response.json({ ok: true }));
    },
  });
});

after(() => rm(directory, { recursive: true }));

test('une adresse d’écran affiche le front, même après un rechargement', async () => {
  const response = await content(new Request('app://recallstats/matchup/Ahri/Zed/Mid'));

  assert.equal(await response.text(), '<app-root></app-root>');
  assert.match(response.headers.get('content-type') ?? '', /text\/html/);
});

test('un script garde son type, un fichier absent répond 404', async () => {
  assert.match((await content(new Request('app://recallstats/main.js'))).headers.get('content-type') ?? '', /javascript/);
  assert.equal((await content(new Request('app://recallstats/absent.js'))).status, 404);
});

test('aucun fichier hors du front n’est lisible', async () => {
  for (const path of ['..%2Fsecret.txt', '..%5Csecret.txt', '%2e%2e/secret.txt']) {
    assert.equal((await content(new Request(`app://recallstats/${path}`))).status, 404, path);
  }
});

test('un appel à l’API part au serveur avec sa recherche et le joueur affiché, sans les en-têtes de la fenêtre', async () => {
  sent = [];
  await content(new Request('app://recallstats/api/matchups?championId=Ahri', { headers: { accept: 'application/json', 'x-player-riot-id': 'Zephyr%23EUW', 'x-player-region': 'EUW', 'x-fenetre': '1' } }));

  assert.equal(sent[0]?.url, 'https://serveur.test/api/matchups?championId=Ahri');
  assert.deepEqual([...new Headers(sent[0]?.init.headers).keys()], ['accept', 'x-player-region', 'x-player-riot-id']);
});
