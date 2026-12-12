import { contextBridge, ipcRenderer } from 'electron';

// Seule porte entre la page et le PC : lire la partie. La page n'a accès ni à Node, ni aux fichiers.
contextBridge.exposeInMainWorld('recallStats', {
  readGame: () => ipcRenderer.invoke('read-game'),
});
