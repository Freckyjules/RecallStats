/** Délai entre deux recherches de mise à jour. */
export const CHECK_INTERVAL_MS = 60 * 60 * 1_000;

/** Ce dont l'application a besoin d'electron-updater. */
export interface Updater {
  autoDownload: boolean;
  autoInstallOnAppQuit: boolean;
  on(event: 'update-downloaded', listener: (info: { version: string }) => void): unknown;
  on(event: 'error', listener: (error: Error) => void): unknown;
  checkForUpdates(): Promise<unknown>;
  quitAndInstall(isSilent: boolean, isForceRunAfter: boolean): void;
}

/** Cherche et télécharge les nouvelles versions, et les propose hors partie. */
export class UpdateManager {
  private readonly updater: Updater;
  private readonly isInGame: () => Promise<boolean>;
  private downloadedVersion: string | null = null;

  constructor(updater: Updater, isInGame: () => Promise<boolean>) {
    this.updater = updater;
    this.isInGame = isInGame;
  }

  /** Cherche une première fois, puis régulièrement. Une version téléchargée s'installe au plus tard à la fermeture. */
  start(): void {
    this.updater.autoDownload = true;
    this.updater.autoInstallOnAppQuit = true;
    this.updater.on('update-downloaded', ({ version }) => (this.downloadedVersion = version));
    // Sans écoute, une erreur de téléchargement arrêterait l'application.
    this.updater.on('error', (error) => console.warn('Mise à jour impossible pour le moment :', error.message));

    void this.check();
    setInterval(() => void this.check(), CHECK_INTERVAL_MS);
  }

  /** Version prête à installer ; `null` s'il n'y en a pas, ou pendant une partie. */
  async readyVersion(): Promise<string | null> {
    return this.downloadedVersion !== null && !(await this.isInGame()) ? this.downloadedVersion : null;
  }

  /** Redémarre sur la nouvelle version ; sans effet pendant une partie, même si elle vient de commencer. */
  async install(): Promise<void> {
    if ((await this.readyVersion()) !== null) {
      this.updater.quitAndInstall(true, true);
    }
  }

  private async check(): Promise<void> {
    try {
      await this.updater.checkForUpdates();
    } catch {
      // Déjà signalé par l'événement « error » ; la prochaine recherche réessaiera.
    }
  }
}
