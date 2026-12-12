import { After, Before, Given, Then, When } from '@cucumber/cucumber';
import assert from 'node:assert/strict';
import { mkdtemp, rm, writeFile } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { createAppContent } from '../app-content';
import { ApplicationWorld } from './application.steps';

const SERVER = 'https://serveur.test';

/** État d'un scénario : l'application installée dans un dossier temporaire, devant un faux serveur. */
interface InstallationWorld extends ApplicationWorld {
  directory: string;
  serverAnswers: boolean;
  received: { url: string; body: string }[];
  screen: string;
  data: Response;
  open: (path: string, init?: RequestInit) => Promise<Response>;
}

Before({ tags: '@US-4.2' }, async function (this: InstallationWorld) {
  this.directory = await mkdtemp(join(tmpdir(), 'recallstats-'));
  this.serverAnswers = true;
  this.received = [];
  this.openApplication = async () => {
    this.screen = await (await this.open('/')).text();
    this.data = await this.open('/api/tracked-account');
  };
});

After({ tags: '@US-4.2' }, async function (this: InstallationWorld) {
  await rm(this.directory, { recursive: true });
});

Given("l'application est installée", async function (this: InstallationWorld) {
  await writeFile(join(this.directory, 'index.html'), '<app-root>Accueil</app-root>');
  const content = createAppContent({
    frontDirectory: this.directory,
    serverUrl: SERVER,
    send: async (url, init) => {
      if (!this.serverAnswers) {
        throw new TypeError('fetch failed');
      }
      this.received.push({ url, body: init.body ? await new Response(init.body).text() : '' });
      return Response.json({ gameName: 'Zephyr' });
    },
  });
  this.open = (path, init) => content(new Request(`app://recallstats${path}`, init));
});

Given('le serveur de RecallStats ne répond pas', function (this: InstallationWorld) {
  this.serverAnswers = false;
});

When("j'enregistre la note {string} depuis l'application", async function (this: InstallationWorld, text: string) {
  this.data = await this.open('/api/matchup-notes/free', {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ text }),
  });
});

Then("l'écran d'accueil s'affiche", function (this: InstallationWorld) {
  assert.match(this.screen, /Accueil/);
});

Then('mes données viennent du serveur de RecallStats', async function (this: InstallationWorld) {
  assert.equal(this.received[0]?.url, `${SERVER}/api/tracked-account`);
  assert.deepEqual(await this.data.json(), { gameName: 'Zephyr' });
});

Then('le serveur de RecallStats reçoit la note {string}', function (this: InstallationWorld, text: string) {
  assert.deepEqual(JSON.parse(this.received[0]?.body ?? ''), { text });
});

Then("l'application signale que le serveur est injoignable", async function (this: InstallationWorld) {
  assert.equal(this.data.status, 503);
  assert.equal(((await this.data.json()) as { code: string }).code, 'Server.Unreachable');
});
