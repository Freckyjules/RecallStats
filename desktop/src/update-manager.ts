/** Délai entre deux recherches de mise à jour. */
export const CHECK_INTERVAL_MS = 60 * 60 * 1_000;

/** Résultat d'une recherche demandée par l'utilisateur. */
export type UpdateCheck =
  | { status: 'up-to-date'; version: string }
  | { status: 'downloading'; version: string }
  | { status: 'ready'; version: string }
  | { status: 'failed' };

/** Version trouvée par electron-updater ; `null` quand il ne peut pas chercher (application non installée). */
export interface FoundUpdate {
  isUpdateAvailable: boolean;
  updateInfo: { version: string };
  downloadPromise?: Promise<unknown> | null;
}

/** Ce dont l'application a besoin d'electron-updater. */
export interface Updater {
  autoDownload: boolean;
  autoInstallOnAppQuit: boolean;
  on(event: 'update-downloaded', listener: (info: { version: string }) => void): unknown;
  on(event: 'error', listener: (error: Error) => void): unknown;
  checkForUpdates(): Promise<FoundUpdate | null>;
  quitAndInstall(isSilent: boolean, isForceRunAfter: boolean): void;
}

/** Cherche et télécharge les nouvelles versions, et les propose hors partie. */
export class UpdateManager {
  private readonly updater: Updater;
  private readonly isInGame: () => Promise<boolean>;
  private downloadedVersion: string | null = null;
  private download: Promise<unknown> | null = null;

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

  /** Cherche tout de suite, sans attendre la fin d'un éventuel téléchargement. */
  async check(): Promise<UpdateCheck> {
    try {
      const found = await this.updater.checkForUpdates();
      if (found === null) {
        return { status: 'failed' };
      }

      const version = found.updateInfo.version;
      if (!found.isUpdateAvailable) {
        return { status: 'up-to-date', version };
      }

      // L'échec est signalé par l'événement « error », et lu par finishDownload.
      this.download = found.downloadPromise?.catch(() => undefined) ?? null;
      return { status: version === this.downloadedVersion ? 'ready' : 'downloading', version };
    } catch {
      // Déjà signalé par l'événement « error » ; la prochaine recherche réessaiera.
      return { status: 'failed' };
    }
  }

  /** Attend la fin du téléchargement en cours et dit si une version est prête, même pendant une partie. */
  async finishDownload(): Promise<UpdateCheck> {
    await this.download;
    return this.downloadedVersion === null ? { status: 'failed' } : { status: 'ready', version: this.downloadedVersion };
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
}
