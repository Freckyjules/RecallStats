import { After, Before, Given, Then, When } from '@cucumber/cucumber';
import assert from 'node:assert/strict';
import { mock } from 'node:test';
import { CHECK_INTERVAL_MS, FoundUpdate, UpdateCheck, UpdateManager, Updater } from '../update-manager';
import { ApplicationWorld } from './application.steps';

/**
 * Fausse bibliothèque de mise à jour : une version publiée plus récente est téléchargée à la recherche suivante.
 * Comme la vraie, elle rend la main avant la fin du téléchargement.
 */
class FakeUpdater implements Updater {
  autoDownload = false;
  autoInstallOnAppQuit = false;
  installed = '';
  published = '';
  isOnline = true;
  hasRestarted = false;
  private downloaded = '';
  private readonly downloadListeners: ((info: { version: string }) => void)[] = [];
  private readonly errorListeners: ((error: Error) => void)[] = [];

  on(event: string, listener: never): void {
    (event === 'error' ? this.errorListeners : this.downloadListeners).push(listener);
  }

  async checkForUpdates(): Promise<FoundUpdate> {
    this.failWhenOffline();

    const isUpdateAvailable = this.published > this.installed;
    return {
      isUpdateAvailable,
      updateInfo: { version: isUpdateAvailable ? this.published : this.installed },
      downloadPromise: this.autoDownload && isUpdateAvailable ? this.downloadUpdate() : null,
    };
  }

  quitAndInstall(): void {
    this.installed = this.downloaded;
    this.hasRestarted = true;
  }

  private async downloadUpdate(): Promise<void> {
    await settle();
    this.failWhenOffline();
    this.downloaded = this.published;
    this.downloadListeners.forEach((listener) => listener({ version: this.published }));
  }

  private failWhenOffline(): void {
    if (!this.isOnline) {
      const error = new Error('net::ERR_INTERNET_DISCONNECTED');
      this.errorListeners.forEach((listener) => listener(error));
      throw error;
    }
  }

  quit(): void {
    if (this.autoInstallOnAppQuit && this.downloaded) {
      this.installed = this.downloaded;
    }
  }
}

interface UpdateWorld extends ApplicationWorld {
  updater: FakeUpdater;
  isInGame: boolean;
  manager: UpdateManager;
  check: UpdateCheck;
}

/** Laisse passer un tour de boucle : la durée d'un téléchargement. */
const settle = () => new Promise((resolve) => setImmediate(resolve));

/** Laisse aboutir les recherches lancées sans être attendues, téléchargement compris. */
async function settleCheck(): Promise<void> {
  await settle();
  await settle();
}

async function assertProposed(world: UpdateWorld, version: string | null): Promise<void> {
  assert.equal(await world.manager.readyVersion(), version);
}

Before({ tags: '@US-4.4 or @US-4.5' }, function (this: UpdateWorld) {
  mock.timers.enable({ apis: ['setInterval'] });
  mock.method(console, 'warn', () => undefined);
  this.updater = new FakeUpdater();
  this.isInGame = false;
  this.openApplication = async () => {
    this.manager = new UpdateManager(this.updater, () => Promise.resolve(this.isInGame));
    this.manager.start();
    await settleCheck();
  };
});

After({ tags: '@US-4.4 or @US-4.5' }, () => {
  mock.timers.reset();
  mock.restoreAll();
});

Given('la version {string} de l\'application est installée', function (this: UpdateWorld, version: string) {
  this.updater.installed = version;
});

Given('la version {string} est publiée', function (this: UpdateWorld, version: string) {
  this.updater.published = version;
});

Given("l'application est ouverte", async function (this: UpdateWorld) {
  await this.openApplication();
  await assertProposed(this, null);
});

Given('je suis en partie', function (this: UpdateWorld) {
  this.isInGame = true;
});

Given('Internet est coupé', function (this: UpdateWorld) {
  this.updater.isOnline = false;
});

Given('une mise à jour vers la version {string} est prête', async function (this: UpdateWorld, version: string) {
  this.updater.published = version;
  await this.openApplication();
  await assertProposed(this, version);
});

Given('une mise à jour vers la version {string} attend la fin de ma partie', async function (this: UpdateWorld, version: string) {
  this.updater.published = version;
  this.isInGame = true;
  await this.openApplication();
  await assertProposed(this, null);

  // Un clic arrivé trop tard, partie commencée, ne doit rien couper.
  await this.manager.install();
  assert.equal(this.updater.hasRestarted, false);
});

When('une heure passe', async () => {
  mock.timers.tick(CHECK_INTERVAL_MS);
  await settleCheck();
});

When('je cherche une mise à jour', async function (this: UpdateWorld) {
  this.check = await this.manager.check();
});

When('le téléchargement se termine', async function (this: UpdateWorld) {
  this.check = await this.manager.finishDownload();
});

When('Internet se coupe pendant le téléchargement', async function (this: UpdateWorld) {
  this.updater.isOnline = false;
  this.check = await this.manager.finishDownload();
});

When('Internet revient', function (this: UpdateWorld) {
  this.updater.isOnline = true;
});

When('ma partie se termine', function (this: UpdateWorld) {
  this.isInGame = false;
});

When("j'appuie sur \"Redémarrer\"", async function (this: UpdateWorld) {
  await this.manager.install();
});

When("je ferme l'application", function (this: UpdateWorld) {
  this.updater.quit();
});

Then('la mise à jour vers la version {string} est proposée', async function (this: UpdateWorld, version: string) {
  await assertProposed(this, version);
});

Then('la mise à jour vers la version {string} est proposée une fois téléchargée', async function (this: UpdateWorld, version: string) {
  assert.deepEqual(await this.manager.finishDownload(), { status: 'ready', version });
  await assertProposed(this, version);
});

Then("la recherche indique que l'application est à jour en version {string}", function (this: UpdateWorld, version: string) {
  assert.deepEqual(this.check, { status: 'up-to-date', version });
});

Then('la recherche indique que la version {string} se télécharge', function (this: UpdateWorld, version: string) {
  assert.deepEqual(this.check, { status: 'downloading', version });
});

Then('la recherche indique que la version {string} est prête', function (this: UpdateWorld, version: string) {
  assert.deepEqual(this.check, { status: 'ready', version });
});

Then("la recherche indique qu'elle a échoué", function (this: UpdateWorld) {
  assert.deepEqual(this.check, { status: 'failed' });
});

Then("aucune mise à jour n'est proposée", async function (this: UpdateWorld) {
  await assertProposed(this, null);
});

Then("l'application redémarre en version {string}", function (this: UpdateWorld, version: string) {
  assert.equal(this.updater.hasRestarted, true);
  assert.equal(this.updater.installed, version);
});

Then('la version {string} est installée', function (this: UpdateWorld, version: string) {
  assert.equal(this.updater.installed, version);
});
