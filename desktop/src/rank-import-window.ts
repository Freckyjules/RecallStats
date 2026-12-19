import { BrowserWindow, session } from 'electron';
import { ImportPlayer, ImportedRank, isRankSiteUrl, profileUrl, readRanks } from './rank-import';

export type RankImportReading =
  | { status: 'read'; points: ImportedRank[] }
  | { status: 'cancelled' }
  | { status: 'not-found' };

const PARTITION = 'persist:rank-import';

let opened: BrowserWindow | null = null;

/**
 * Ouvre le profil dans une fenêtre visible et attend que ses données soient affichées.
 * Rien n'est contourné : si le site demande une vérification, c'est le joueur qui la passe, ou qui ferme la fenêtre.
 */
export function readRankHistory(player: ImportPlayer, parent: BrowserWindow | null): Promise<RankImportReading> {
  if (opened !== null) {
    opened.focus();
    return Promise.resolve({ status: 'cancelled' });
  }

  // Une session à part, sans aucun droit : le site ne voit ni l'application ni ses données.
  const isolated = session.fromPartition(PARTITION);
  isolated.setPermissionRequestHandler((_contents, _permission, callback) => callback(false));
  isolated.removeAllListeners('will-download');
  isolated.on('will-download', (event) => event.preventDefault());

  const window = new BrowserWindow({
    width: 1100,
    height: 800,
    parent: parent ?? undefined,
    title: 'Import depuis LeagueOfGraphs — fermer pour annuler',
    autoHideMenuBar: true,
    webPreferences: { partition: PARTITION, contextIsolation: true, nodeIntegration: false, sandbox: true },
  });
  opened = window;
  window.on('page-title-updated', (event) => event.preventDefault());
  window.webContents.setWindowOpenHandler(() => ({ action: 'deny' }));
  window.webContents.on('will-navigate', (event) => {
    if (!isRankSiteUrl(event.url)) {
      event.preventDefault();
    }
  });

  return new Promise((resolve) => {
    let done = false;
    const finish = (reading: RankImportReading) => {
      if (!done) {
        done = true;
        resolve(reading);
        if (!window.isDestroyed()) {
          window.destroy();
        }
      }
    };

    window.on('closed', () => {
      opened = null;
      finish({ status: 'cancelled' });
    });
    window.webContents.on('did-navigate', (_event, _url, httpResponseCode) => {
      if (httpResponseCode === 404) {
        finish({ status: 'not-found' });
      }
    });
    // La page est relue à chaque chargement : après une vérification du site, elle se recharge.
    window.webContents.on('did-finish-load', () => {
      window.webContents
        .executeJavaScript('Array.from(document.scripts, (script) => script.textContent)')
        .then((scripts: string[]) => {
          const points = readRanks(scripts);
          if (points.length > 0) {
            finish({ status: 'read', points });
          }
        })
        .catch(() => undefined);
    });
    // L'échec du chargement laisse la fenêtre ouverte sur l'erreur : le joueur la ferme.
    window.loadURL(profileUrl(player)).catch(() => undefined);
  });
}
