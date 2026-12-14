import { contextBridge, ipcRenderer } from 'electron';

// Seules portes entre la page et le PC : lire la partie et mettre à jour l'application. La page n'a accès ni à Node, ni aux fichiers.
contextBridge.exposeInMainWorld('recallStats', {
  readGame: () => ipcRenderer.invoke('read-game'),
  checkUpdate: () => ipcRenderer.invoke('check-update'),
  finishUpdateDownload: () => ipcRenderer.invoke('finish-update-download'),
  readyUpdate: () => ipcRenderer.invoke('ready-update'),
  installUpdate: () => ipcRenderer.invoke('install-update'),
});
