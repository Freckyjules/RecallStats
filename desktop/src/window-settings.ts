import { readFileSync } from 'node:fs';
import { writeFile } from 'node:fs/promises';

/** Taille de la fenêtre quand elle n'occupe pas tout l'écran. */
export const WINDOW_SIZE = { width: 1280, height: 860 };

const WINDOW_MODES = ['windowed', 'maximized', 'fullscreen'] as const;

/** Affichage de la fenêtre : fenêtrée, agrandie (barre des tâches visible) ou en plein écran. */
export type WindowMode = (typeof WINDOW_MODES)[number];

export interface Rectangle {
  x: number;
  y: number;
  width: number;
  height: number;
}

/** Écran branché au PC ; `workArea` exclut la barre des tâches. */
export interface Screen {
  id: number;
  label: string;
  bounds: Rectangle;
  workArea: Rectangle;
  isPrimary: boolean;
}

/** Réglages affichés par la page : les écrans branchés et les choix en cours. */
export interface WindowSettingsView {
  screens: Screen[];
  screenId: number;
  mode: WindowMode;
}

/** Choix envoyé par la page. */
export interface WindowChoice {
  screenId: number;
  mode: WindowMode;
}

/** Ce dont les réglages ont besoin de la fenêtre d'Electron. */
export interface PlaceableWindow {
  isFullScreen(): boolean;
  isMaximized(): boolean;
  setFullScreen(flag: boolean): void;
  unmaximize(): void;
  maximize(): void;
  setBounds(bounds: Rectangle): void;
}

/** Choix enregistré ; la place de l'écran sert à le retrouver si Windows change son identifiant. */
interface SavedSettings {
  screen: { id: number; bounds: Rectangle } | null;
  mode: WindowMode;
}

/** Retient sur ce PC l'écran et l'affichage choisis, et place la fenêtre en conséquence. */
export class WindowSettings {
  private readonly file: string;
  private readonly listScreens: () => Screen[];
  private saved: SavedSettings;

  constructor(file: string, listScreens: () => Screen[]) {
    this.file = file;
    this.listScreens = listScreens;
    this.saved = readSettings(file);
  }

  view(): WindowSettingsView {
    return { screens: this.listScreens(), screenId: this.screen().id, mode: this.saved.mode };
  }

  /** Enregistre un choix ; sans effet s'il ne correspond à aucun écran ou affichage connu. */
  async save(choice: WindowChoice): Promise<void> {
    const screen = this.listScreens().find(({ id }) => id === choice?.screenId);
    if (screen === undefined || !WINDOW_MODES.includes(choice.mode)) {
      return;
    }
    // Choisir l'affichage ne doit pas faire oublier un écran débranché : il reviendra.
    const keepsScreen = screen.id === this.screen().id;
    this.saved = { screen: keepsScreen ? this.saved.screen : { id: screen.id, bounds: screen.bounds }, mode: choice.mode };
    await writeFile(this.file, JSON.stringify(this.saved));
  }

  /** Place la fenêtre au centre de l'écran choisi, dans l'affichage choisi. */
  place(window: PlaceableWindow): void {
    // Windows ne déplace pas une fenêtre agrandie ou en plein écran.
    if (window.isFullScreen()) {
      window.setFullScreen(false);
    }
    if (window.isMaximized()) {
      window.unmaximize();
    }
    window.setBounds(centered(this.screen().workArea));

    if (this.saved.mode === 'maximized') {
      window.maximize();
    } else if (this.saved.mode === 'fullscreen') {
      window.setFullScreen(true);
    }
  }

  /** Écran choisi, ou l'écran principal s'il n'y en a pas ou s'il est débranché. */
  private screen(): Screen {
    const screens = this.listScreens();
    const chosen = this.saved.screen;
    const found =
      screens.find(({ id }) => id === chosen?.id) ??
      screens.find(({ bounds }) => chosen !== null && isSame(bounds, chosen.bounds)) ??
      screens.find(({ isPrimary }) => isPrimary) ??
      screens[0];
    if (found === undefined) {
      throw new Error('Aucun écran branché.');
    }
    return found;
  }
}

function readSettings(file: string): SavedSettings {
  try {
    const { screen, mode } = JSON.parse(readFileSync(file, 'utf8')) as Partial<SavedSettings>;
    return {
      screen: typeof screen?.id === 'number' && screen.bounds !== undefined ? screen : null,
      mode: mode !== undefined && WINDOW_MODES.includes(mode) ? mode : 'windowed',
    };
  } catch {
    // Premier lancement, ou fichier abîmé : les réglages par défaut.
    return { screen: null, mode: 'windowed' };
  }
}

function centered(area: Rectangle): Rectangle {
  const width = Math.min(WINDOW_SIZE.width, area.width);
  const height = Math.min(WINDOW_SIZE.height, area.height);
  return { x: area.x + Math.round((area.width - width) / 2), y: area.y + Math.round((area.height - height) / 2), width, height };
}

function isSame(a: Rectangle, b: Rectangle): boolean {
  return a.x === b.x && a.y === b.y && a.width === b.width && a.height === b.height;
}
