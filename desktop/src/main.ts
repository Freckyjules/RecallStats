import { BrowserWindow, app, ipcMain, session, shell } from 'electron';
import { join } from 'node:path';
import { readGame } from './live-client';

/** Adresse du front : le PC en développement, le site une fois RecallStats hébergé. */
const APP_URL = new URL(process.env['RECALLSTATS_URL'] ?? 'http://localhost:4200');
const RETRY_MS = 3_000;
const BACKGROUND = '#0e1014';

const UNREACHABLE_PAGE = `data:text/html;charset=utf-8,${encodeURIComponent(`<!doctype html><html lang="fr"><title>RecallStats</title>
<body style="margin:0;height:100vh;display:grid;place-items:center;background:${BACKGROUND};color:#e8eaf0;font:16px system-ui">
<p role="status">RecallStats ne répond pas. Nouvel essai dans quelques secondes…</p></body></html>`)}`;

let mainWindow: BrowserWindow | null = null;

function isAppUrl(url: string): boolean {
  return URL.canParse(url) && new URL(url).origin === APP_URL.origin;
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

function openOutside(url: string): void {
  if (url.startsWith('https://')) {
    void shell.openExternal(url);
  }
}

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
    ipcMain.handle('read-game', (event) => (isAppUrl(event.senderFrame?.url ?? '') ? readGame() : null));
    createWindow();
  });
}
