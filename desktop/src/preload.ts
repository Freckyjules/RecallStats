import { contextBridge, ipcRenderer } from 'electron';

// Seules portes entre la page et le PC : lire la partie, lire l'historique de rang, mettre à jour l'application et régler sa fenêtre. La page n'a accès ni à Node, ni aux fichiers.
contextBridge.exposeInMainWorld('recallStats', {
  readGame: () => ipcRenderer.invoke('read-game'),
  readRankHistory: (player: unknown) => ipcRenderer.invoke('read-rank-history', player),
  checkUpdate: () => ipcRenderer.invoke('check-update'),
  finishUpdateDownload: () => ipcRenderer.invoke('finish-update-download'),
  readyUpdate: () => ipcRenderer.invoke('ready-update'),
  installUpdate: () => ipcRenderer.invoke('install-update'),
  readWindowSettings: () => ipcRenderer.invoke('read-window-settings'),
  saveWindowSettings: (choice: unknown) => ipcRenderer.invoke('save-window-settings', choice),
});
