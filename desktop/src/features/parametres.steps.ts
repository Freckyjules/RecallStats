import { After, Before, Given, Then, When } from '@cucumber/cucumber';
import assert from 'node:assert/strict';
import { mkdtemp, rm } from 'node:fs/promises';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { PlaceableWindow, Rectangle, Screen, WindowChoice, WindowMode, WindowSettings } from '../window-settings';
import { ApplicationWorld } from './application.steps';

const MODES: Record<string, WindowMode> = { Fenêtré: 'windowed', Agrandi: 'maximized', 'Plein écran': 'fullscreen' };

/** Fausse fenêtre qui, comme sous Windows, ne se déplace pas tant qu'elle est agrandie ou en plein écran. */
class FakeWindow implements PlaceableWindow {
  bounds: Rectangle = { x: 0, y: 0, width: 0, height: 0 };
  mode: WindowMode = 'windowed';

  isFullScreen(): boolean {
    return this.mode === 'fullscreen';
  }

  isMaximized(): boolean {
    return this.mode === 'maximized';
  }

  setFullScreen(flag: boolean): void {
    this.mode = flag ? 'fullscreen' : 'windowed';
  }

  unmaximize(): void {
    this.mode = 'windowed';
  }

  maximize(): void {
    this.mode = 'maximized';
  }

  setBounds(bounds: Rectangle): void {
    if (this.mode === 'windowed') {
      this.bounds = bounds;
    }
  }
}

interface SettingsWorld extends ApplicationWorld {
  directory: string;
  allScreens: Record<string, Screen>;
  screens: Screen[];
  settings: WindowSettings;
  window: FakeWindow;
  choose: (choice: Partial<WindowChoice>) => Promise<void>;
}

function screen(id: number, x: number, isPrimary: boolean): Screen {
  return { id, label: `Écran ${id}`, bounds: { x, y: 0, width: 1920, height: 1080 }, workArea: { x, y: 0, width: 1920, height: 1040 }, isPrimary };
}

function named(world: SettingsWorld, name: string): Screen {
  const found = world.allScreens[name];
  assert.ok(found, `Écran inconnu : ${name}`);
  return found;
}

Before({ tags: '@US-4.6' }, async function (this: SettingsWorld) {
  this.directory = await mkdtemp(join(tmpdir(), 'recallstats-'));
  // Chaque lancement relit le fichier, comme l'application.
  const launch = () => (this.settings = new WindowSettings(join(this.directory, 'fenetre.json'), () => this.screens));
  this.openApplication = async () => {
    launch();
    this.window = new FakeWindow();
    this.settings.place(this.window);
  };
  this.choose = async (choice) => {
    const { screenId, mode } = launch().view();
    await this.settings.save({ screenId, mode, ...choice });
  };
});

After({ tags: '@US-4.6' }, async function (this: SettingsWorld) {
  await rm(this.directory, { recursive: true });
});

Given('le PC a un écran principal et un second écran', function (this: SettingsWorld) {
  this.allScreens = { principal: screen(1, 0, true), second: screen(2, -1920, false) };
  this.screens = Object.values(this.allScreens);
});

Given("j'ai choisi l'écran {string}", async function (this: SettingsWorld, name: string) {
  await this.choose({ screenId: named(this, name).id });
});

Given("j'ai choisi l'affichage {string}", async function (this: SettingsWorld, mode: string) {
  await this.choose({ mode: MODES[mode] });
});

Given("l'écran {string} est débranché", function (this: SettingsWorld, name: string) {
  this.screens = this.screens.filter((s) => s !== named(this, name));
});

Given("l'écran {string} a été débranché, puis rebranché", async function (this: SettingsWorld, name: string) {
  const all = this.screens;
  this.screens = all.filter((s) => s !== named(this, name));
  await this.openApplication();
  // Changer l'affichage entre-temps ne fait pas oublier l'écran.
  await this.choose({ mode: 'maximized' });

  // Windows peut donner un nouvel identifiant à un écran rebranché.
  this.allScreens[name] = { ...named(this, name), id: 99 };
  this.screens = Object.values(this.allScreens);
});

Given("l'application est déjà ouverte", async function (this: SettingsWorld) {
  await this.openApplication();
});

When("je choisis l'écran {string}", async function (this: SettingsWorld, name: string) {
  await this.settings.save({ screenId: named(this, name).id, mode: this.settings.view().mode });
  this.settings.place(this.window);
});

Then("la fenêtre est sur l'écran {string}", function (this: SettingsWorld, name: string) {
  const { x, width } = named(this, name).bounds;
  assert.ok(this.window.bounds.x >= x && this.window.bounds.x + this.window.bounds.width <= x + width);
});

Then('la fenêtre est en affichage {string}', function (this: SettingsWorld, mode: string) {
  assert.equal(this.window.mode, MODES[mode]);
});
