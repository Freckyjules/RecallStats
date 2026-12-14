import { BrowserWindow, app, ipcMain, net, protocol, session, shell } from 'electron';
import { autoUpdater } from 'electron-updater';
import { join } from 'node:path';
import { createAppContent } from './app-content';
import { readGame } from './live-client';
import { UpdateManager } from './update-manager';

const APP_SCHEME = 'app';
/** Adresse du front : livré avec l'application installée, servi par Angular en développement. */
const APP_URL = new URL(app.isPackaged ? `${APP_SCHEME}://recallstats/` : (process.env['RECALLSTATS_URL'] ?? 'http://localhost:4200'));
/** Serveur de RecallStats, pour l'application installée. */
const SERVER_URL = process.env['RECALLSTATS_SERVER'] ?? 'https://recallstats-api.tradia.tech';
const RETRY_MS = 3_000;
const BACKGROUND = '#0e1014';

const UNREACHABLE_PAGE = `data:text/html;charset=utf-8,${encodeURIComponent(`<!doctype html><html lang="fr"><title>RecallStats</title>
<body style="margin:0;height:100vh;display:grid;place-items:center;background:${BACKGROUND};color:#e8eaf0;font:16px system-ui">
<p role="status">RecallStats ne répond pas. Nouvel essai dans quelques secondes…</p></body></html>`)}`;

let mainWindow: BrowserWindow | null = null;

function isAppUrl(url: string): boolean {
  // L'origine d'une adresse app:// vaut toujours « null » : on compare le protocole et l'hôte.
  const parsed = URL.parse(url);
  return parsed?.protocol === APP_URL.protocol && parsed.host === APP_URL.host;
}

function createWindow(): void {
  const window = new BrowserWindow({
    width: 1280,
    height: 860,
    minWidth: 480,
    minHeight: 480,
    title: 'RecallStats',
    backgroundColor: BACKGROUND,
    autoHideMenuBar: true,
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
function handle<T>(channel: string, action: () => Promise<T>): void {
  ipcMain.handle(channel, (event) => (isAppUrl(event.senderFrame?.url ?? '') ? action() : null));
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
    handle('check-update', () => updates.check());
    handle('finish-update-download', () => updates.finishDownload());
    handle('ready-update', () => updates.readyVersion());
    handle('install-update', () => updates.install());
    createWindow();
  });
}
