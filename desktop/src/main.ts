import { BrowserWindow, app, ipcMain, net, protocol, screen, session, shell } from 'electron';
import { autoUpdater } from 'electron-updater';
import { join } from 'node:path';
import { createAppContent } from './app-content';
import { readGame } from './live-client';
import { isImportPlayer } from './rank-import';
import { readRankHistory } from './rank-import-window';
import { UpdateManager } from './update-manager';
import { Screen, WINDOW_SIZE, WindowChoice, WindowSettings, WindowSettingsView } from './window-settings';

const APP_SCHEME = 'app';
/** Adresse du front : livré avec l'application installée, servi par Angular en développement. */
const APP_URL = new URL(app.isPackaged ? `${APP_SCHEME}://recallstats/` : (process.env['RECALLSTATS_URL'] ?? 'http://localhost:4200'));
/** Serveur de RecallStats, pour l'application installée. */
const SERVER_URL = process.env['RECALLSTATS_SERVER'] ?? 'https://recallstats-api.tradia.tech';
const RETRY_MS = 3_000;
const BACKGROUND = '#0e1014';
/** Hauteur de l'en-tête du front (52 px), sans son filet du bas : les boutons de Windows ne doivent pas le couvrir. */
const TITLE_BAR_HEIGHT = 51;

const UNREACHABLE_PAGE = `data:text/html;charset=utf-8,${encodeURIComponent(`<!doctype html><html lang="fr"><title>RecallStats</title>
<body style="margin:0;height:100vh;display:grid;place-items:center;background:${BACKGROUND};color:#e8eaf0;font:16px system-ui">
<p role="status">RecallStats ne répond pas. Nouvel essai dans quelques secondes…</p></body></html>`)}`;

let mainWindow: BrowserWindow | null = null;

function isAppUrl(url: string): boolean {
  // L'origine d'une adresse app:// vaut toujours « null » : on compare le protocole et l'hôte.
  const parsed = URL.parse(url);
  return parsed?.protocol === APP_URL.protocol && parsed.host === APP_URL.host;
}

/** Écrans branchés, l'écran principal en premier. */
function listScreens(): Screen[] {
  const primaryId = screen.getPrimaryDisplay().id;
  return screen
    .getAllDisplays()
    .map(({ id, label, bounds, workArea }) => ({ id, label, bounds, workArea, isPrimary: id === primaryId }))
    .sort((a, b) => Number(b.isPrimary) - Number(a.isPrimary));
}

function createWindow(settings: WindowSettings): void {
  const window = new BrowserWindow({
    ...WINDOW_SIZE,
    // Montrée une fois placée : elle ne passe jamais par l'écran principal.
    show: false,
    minWidth: 480,
    minHeight: 480,
    title: 'RecallStats',
    backgroundColor: BACKGROUND,
    autoHideMenuBar: true,
    // Pas de barre de titre Windows : l'en-tête de la page en tient lieu, et Windows y dessine ses trois boutons.
    titleBarStyle: 'hidden',
    titleBarOverlay: { color: BACKGROUND, symbolColor: '#8b91a1', height: TITLE_BAR_HEIGHT },
    webPreferences: {
      preload: join(__dirname, 'preload.js'),
      contextIsolation: true,
      nodeIntegration: false,
      sandbox: true,
      // La fenêtre est souvent cachée par le jeu : sans cela, Chromium ralentirait la surveillance de la partie.
      backgroundThrottling: false,
    },
  });
  mainWindow = window;
  settings.place(window);
  window.show();

  // Un autre site n'a rien à faire dans cette fenêtre : il s'ouvre dans le navigateur.
  window.webContents.setWindowOpenHandler(({ url }) => {
    openOutside(url);
    return { action: 'deny' };
  });
  window.webContents.on('will-navigate', (event) => {
    if (!isAppUrl(event.url)) {
      event.preventDefault();
      openOutside(event.url);
    }
  });

  window.webContents.on('did-fail-load', (_event, _code, _description, url, isMainFrame) => {
    if (isMainFrame && isAppUrl(url)) {
      void window.loadURL(UNREACHABLE_PAGE);
      setTimeout(() => open(window), RETRY_MS);
    }
  });
  window.on('closed', () => (mainWindow = null));
  open(window);
}

function open(window: BrowserWindow): void {
  if (!window.isDestroyed()) {
    // L'échec est traité par did-fail-load.
    window.loadURL(APP_URL.href).catch(() => undefined);
  }
}

/** Ouvre une porte à la page, et à elle seule : un autre site n'obtient rien. */
function handle<T>(channel: string, action: (argument: unknown) => T | Promise<T>): void {
  ipcMain.handle(channel, (event, argument: unknown) => (isAppUrl(event.senderFrame?.url ?? '') ? action(argument) : null));
}

/** Enregistre le choix, puis l'applique à la fenêtre ouverte pour montrer ce qu'il donne. */
async function saveWindowSettings(settings: WindowSettings, choice: WindowChoice): Promise<WindowSettingsView> {
  await settings.save(choice);
  if (mainWindow !== null) {
    settings.place(mainWindow);
  }
  return settings.view();
}

function openOutside(url: string): void {
  if (url.startsWith('https://')) {
    void shell.openExternal(url);
  }
}

// À déclarer avant le démarrage : app:// se comporte comme un vrai site (routes, stockage, fetch).
protocol.registerSchemesAsPrivileged([{ scheme: APP_SCHEME, privileges: { standard: true, secure: true, supportFetchAPI: true } }]);

// Une seule fenêtre : relancer l'application ramène celle qui est déjà ouverte.
if (!app.requestSingleInstanceLock()) {
  app.quit();
} else {
  app.on('second-instance', () => {
    if (mainWindow?.isMinimized()) {
      mainWindow.restore();
    }
    mainWindow?.focus();
  });
  app.on('window-all-closed', () => app.quit());
  void app.whenReady().then(() => {
    session.defaultSession.setPermissionRequestHandler((_contents, _permission, callback) => callback(false));
    if (app.isPackaged) {
      const frontDirectory = join(app.getAppPath(), 'front');
      protocol.handle(APP_SCHEME, createAppContent({ frontDirectory, serverUrl: SERVER_URL, send: (url, init) => net.fetch(url, init) }));
    }
    const updates = new UpdateManager(autoUpdater, async () => (await readGame()) !== null);
    if (app.isPackaged) {
      updates.start();
    }
    handle('read-game', () => readGame());
    handle('read-rank-history', (player) => (isImportPlayer(player) ? readRankHistory(player, mainWindow) : null));
    handle('check-update', () => updates.check());
    handle('finish-update-download', () => updates.finishDownload());
    handle('ready-update', () => updates.readyVersion());
    handle('install-update', () => updates.install());

    const settings = new WindowSettings(join(app.getPath('userData'), 'fenetre.json'), listScreens);
    handle('read-window-settings', () => settings.view());
    handle('save-window-settings', (choice) => saveWindowSettings(settings, choice as WindowChoice));
    createWindow(settings);
  });
}
